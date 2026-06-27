namespace Girup.Domain.Common;

/// <summary>Marca entidades que pertencem a um tenant (loja/empresa). Base do multi-tenant.</summary>
public interface ITenantOwned
{
    Guid TenantId { get; }
}
