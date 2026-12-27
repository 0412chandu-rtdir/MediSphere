namespace MediSphere.Domain;

/// <summary>Base class for all domain entities. Uses GUID as PK.</summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;

    protected void Touch() => UpdatedAt = DateTime.UtcNow;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}

/// <summary>Marker interface for domain events.</summary>
public interface IDomainEvent { }

/// <summary>Entities that belong to a specific tenant must implement this.</summary>
public interface ITenantEntity
{
    Guid TenantId { get; }
}
