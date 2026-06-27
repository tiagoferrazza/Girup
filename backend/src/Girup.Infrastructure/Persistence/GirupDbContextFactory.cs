using Girup.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Girup.Infrastructure.Persistence;

/// <summary>
/// Factory usada apenas em tempo de design (ex.: `dotnet ef migrations add`).
/// Não é usada em runtime — lá o DbContext vem da injeção de dependência.
/// </summary>
public class GirupDbContextFactory : IDesignTimeDbContextFactory<GirupDbContext>
{
    public GirupDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GirupDbContext>()
            .UseSqlServer("Server=localhost;Database=Girup;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new GirupDbContext(options, new DesignTimeTenant());
    }

    private sealed class DesignTimeTenant : ICurrentTenant
    {
        public Guid? TenantId => null;
    }
}
