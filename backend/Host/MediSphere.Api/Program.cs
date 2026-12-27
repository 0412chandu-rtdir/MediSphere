using System.Text;
using MediSphere.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using MediSphere.Identity.Infrastructure;
using MediSphere.Identity.Infrastructure.Services;
using MediSphere.ClinicalRecords.Infrastructure;
using MediSphere.Prescriptions.Infrastructure;
using MediSphere.PatientPortal.Infrastructure;
using MediSphere.Patients.Infrastructure;
using MediSphere.Providers.Infrastructure;
using MediSphere.Appointments.Infrastructure;
using MediSphere.Organizations.Infrastructure;
using MediSphere.Organizations.Infrastructure.Persistence;
using MediSphere.Identity.Infrastructure.Persistence;
using MediSphere.Laboratory.Infrastructure;
using MediSphere.Laboratory.Infrastructure.Data;
using MediSphere.Billing.Infrastructure;
using MediSphere.Billing.Infrastructure.Data;
using MediSphere.Notifications.Infrastructure;
using MediSphere.Notifications.Infrastructure.Data;
using MediSphere.Fhir.Infrastructure;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .WriteTo.Console());

    // ── JWT config ────────────────────────────────────────────────────────────
    var jwtSection = builder.Configuration.GetSection(JwtOptions.Section);
    builder.Services.Configure<JwtOptions>(jwtSection);
    var jwtOpts = jwtSection.Get<JwtOptions>()
        ?? throw new InvalidOperationException("Jwt config section missing.");

    // ── Modules ───────────────────────────────────────────────────────────────
    builder.Services.AddIdentityModule(builder.Configuration);
    builder.Services.AddOrganizationModule(builder.Configuration);
    builder.Services.AddPatientModule(builder.Configuration);
    builder.Services.AddProviderModule(builder.Configuration);
    builder.Services.AddAppointmentModule(builder.Configuration);
    builder.Services.AddClinicalRecordsModule(builder.Configuration);
    builder.Services.AddPrescriptionsModule(builder.Configuration);
    builder.Services.AddPatientPortalModule();
    builder.Services.AddLaboratoryModule(builder.Configuration);
    builder.Services.AddBillingModule(builder.Configuration);
    builder.Services.AddNotificationsModule(builder.Configuration);
    builder.Services.AddFhirModule();

    // ── JWT Authentication ────────────────────────────────────────────────────
    builder.Services.AddAuthentication(opts =>
    {
        opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        opts.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtOpts.Issuer,
            ValidAudience            = jwtOpts.Audience,
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOpts.SecretKey)),
            ClockSkew = TimeSpan.Zero,
        };
    });

    builder.Services.AddAuthorization();
    builder.Services.AddHttpContextAccessor();

    // ── Controllers + Swagger ─────────────────────────────────────────────────
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title       = "MediSphere API",
            Version     = "v1",
            Description = "Enterprise Healthcare Platform API"
        });
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type         = SecuritySchemeType.Http,
            Scheme       = "bearer",
            BearerFormat = "JWT",
            Description  = "Enter your JWT token"
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });
    });

    // ── CORS (dev: Vite frontend) ─────────────────────────────────────────────
    builder.Services.AddCors(opts => opts.AddPolicy("Dev", p =>
        p.WithOrigins("http://localhost:5173", "https://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()));

    var app = builder.Build();

    // ── Auto-migrate + seed (dev only) ───────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var identityDb = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var orgDb      = scope.ServiceProvider.GetRequiredService<OrganizationDbContext>();
        var patientDb  = scope.ServiceProvider.GetRequiredService<MediSphere.Patients.Infrastructure.Persistence.PatientDbContext>();
        var providerDb = scope.ServiceProvider.GetRequiredService<MediSphere.Providers.Infrastructure.Persistence.ProviderDbContext>();
        var apptDb     = scope.ServiceProvider.GetRequiredService<MediSphere.Appointments.Infrastructure.Persistence.AppointmentDbContext>();
        await identityDb.Database.MigrateAsync();
        await orgDb.Database.MigrateAsync();
        await patientDb.Database.MigrateAsync();
        await providerDb.Database.MigrateAsync();
        await apptDb.Database.MigrateAsync();
        var clinicalDb = scope.ServiceProvider.GetRequiredService<MediSphere.ClinicalRecords.Infrastructure.Persistence.ClinicalDbContext>();
        var rxDb       = scope.ServiceProvider.GetRequiredService<MediSphere.Prescriptions.Infrastructure.Persistence.PrescriptionDbContext>();
        await clinicalDb.Database.MigrateAsync();
        await rxDb.Database.MigrateAsync();
        var labDb      = scope.ServiceProvider.GetRequiredService<LaboratoryDbContext>();
        var billingDb  = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
        await labDb.Database.MigrateAsync();
        await billingDb.Database.MigrateAsync();
        var notificationsDb = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
        await notificationsDb.Database.MigrateAsync();
        await DatabaseSeeder.SeedAsync(app.Services);
    }

    // ── Middleware ────────────────────────────────────────────────────────────
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "MediSphere API v1"));
    }

    app.UseHttpsRedirection();
    app.UseCors("Dev");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
       .AllowAnonymous();

    Log.Information("MediSphere API starting on {Environment}", app.Environment.EnvironmentName);
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "MediSphere API failed to start");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
