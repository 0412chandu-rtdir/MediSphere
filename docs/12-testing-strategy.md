# 12 — Testing Strategy

## Test Pyramid

```
        [E2E Tests]              Playwright — full user workflows
       [Integration Tests]       Testcontainers — real DB, real API
      [Unit Tests]               xUnit — domain logic, handlers, validators
```

## Backend Tests

### Unit Tests
- **What**: Domain entities, value objects, business rules, command/query handlers
- **Tool**: xUnit + Moq
- **Location**: `tests/MediSphere.UnitTests/`
- **Coverage target**: All domain logic, all handlers

```csharp
// Example
[Fact]
public void Encounter_Sign_ShouldLockRecord()
{
    var encounter = Encounter.Create(...);
    encounter.Sign(signedById);
    Assert.Equal(EncounterStatus.Signed, encounter.Status);
    Assert.Throws<DomainException>(() => encounter.UpdateNote(...));
}
```

### Integration Tests
- **What**: API endpoints with real SQL Server (via Testcontainers), real EF Core
- **Tool**: xUnit + Testcontainers + WebApplicationFactory
- **Location**: `tests/MediSphere.IntegrationTests/`
- **Coverage target**: All API endpoints, all business workflows

```csharp
// Example: Tenant isolation test
[Fact]
public async Task GetPatients_ShouldNotReturnOtherTenantsPatients()
{
    // Seed Tenant A patients, Tenant B patients
    // Log in as Tenant A user
    // GET /api/v1/patients → should return only Tenant A's patients
}
```

### Architecture Tests
- **What**: Layer dependency rules, tenant entity rules, naming conventions
- **Tool**: NetArchTest
- **Location**: `tests/MediSphere.ArchitectureTests/`

```csharp
// Example
[Fact]
public void DomainLayer_ShouldNotDependOnInfrastructure()
{
    var result = Types.InAssembly(domainAssembly)
        .ShouldNot().HaveDependencyOn("MediSphere.Infrastructure")
        .GetResult();
    Assert.True(result.IsSuccessful);
}

[Fact]
public void AllTenantEntities_ShouldImplementITenantEntity()
{
    // Any class with TenantId property must implement ITenantEntity
}
```

## Frontend Tests

### Unit Tests
- **What**: Utility functions, Zod schemas, component logic
- **Tool**: Vitest
- **Location**: `frontend/src/**/__tests__/`

### Component Tests
- **What**: Individual components in isolation
- **Tool**: Vitest + React Testing Library
- **Coverage target**: All form components, all data display components

```tsx
// Example
test('PatientSearchForm submits with correct query', async () => {
  render(<PatientSearchForm onSearch={mockFn} />);
  await userEvent.type(screen.getByLabelText('Last Name'), 'Smith');
  await userEvent.click(screen.getByRole('button', { name: 'Search' }));
  expect(mockFn).toHaveBeenCalledWith({ lastName: 'Smith' });
});
```

### E2E Tests
- **What**: Full user workflows in a real browser
- **Tool**: Playwright
- **Location**: `tests/e2e/`
- **Coverage target**: First end-to-end workflow (SaaS Admin → Patient portal)

```typescript
// Example
test('Receptionist books appointment for patient', async ({ page }) => {
  await loginAs(page, 'receptionist@test.org');
  await page.goto('/appointments/new');
  await page.selectOption('[data-testid=patient]', 'John Smith');
  await page.selectOption('[data-testid=provider]', 'Dr. Jane Doe');
  await page.click('[data-testid=slot-10am]');
  await page.click('[data-testid=confirm-booking]');
  await expect(page.locator('[data-testid=confirmation]')).toBeVisible();
});
```

## CI Test Execution

```yaml
# Every PR runs:
1. dotnet build (zero warnings)
2. dotnet test tests/MediSphere.UnitTests
3. dotnet test tests/MediSphere.ArchitectureTests
4. dotnet test tests/MediSphere.IntegrationTests (Testcontainers)
5. npm run build (frontend)
6. npm run lint (zero warnings)
7. npm run test (Vitest)
8. npx playwright test (E2E on staging)
```

## Test Data

- All test data is synthetic (Bogus for C#, Faker for TypeScript)
- Integration tests create their own isolated DB per test run (Testcontainers)
- No shared state between tests
- Each test seeds exactly what it needs
