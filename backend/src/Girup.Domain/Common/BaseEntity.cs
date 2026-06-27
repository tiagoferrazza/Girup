namespace Girup.Domain.Common;

/// <summary>Entidade base: todo agregado tem um identificador único.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}
