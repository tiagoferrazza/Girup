namespace Girup.Domain.Common;

/// <summary>Entidades auditáveis registram quando foram criadas/alteradas.</summary>
public interface IAuditable
{
    DateTimeOffset CreatedAt { get; }
    DateTimeOffset? UpdatedAt { get; }
}
