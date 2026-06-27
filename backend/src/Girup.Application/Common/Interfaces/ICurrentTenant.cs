namespace Girup.Application.Common.Interfaces;

/// <summary>Fornece o tenant atual da requisição (resolvido a partir do JWT/Header na camada de API).</summary>
public interface ICurrentTenant
{
    Guid? TenantId { get; }
}
