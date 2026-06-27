using Girup.Application.Common.Interfaces;

namespace Girup.Api.Multitenancy;

/// <summary>
/// Resolve o tenant atual a partir do claim `tenant_id` do JWT.
/// Em desenvolvimento, aceita também o header `X-Tenant-Id` como facilitador.
/// </summary>
public class HttpCurrentTenant : ICurrentTenant
{
    public Guid? TenantId { get; }

    public HttpCurrentTenant(IHttpContextAccessor accessor)
    {
        var value = accessor.HttpContext?.User?.FindFirst("tenant_id")?.Value
                    ?? accessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();

        if (Guid.TryParse(value, out var id))
            TenantId = id;
    }
}
