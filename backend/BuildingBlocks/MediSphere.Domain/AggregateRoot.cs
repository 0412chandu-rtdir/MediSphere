namespace MediSphere.Domain;

/// <summary>
/// Base class for aggregate roots. An aggregate root is the only entry point
/// through which its child entities may be changed; children are reachable
/// only through the root.
/// </summary>
public abstract class AggregateRoot : Entity
{
}

/// <summary>Marker for aggregate roots that own their persistence boundary.</summary>
public interface IAggregateRoot
{
    Guid Id { get; }
}
