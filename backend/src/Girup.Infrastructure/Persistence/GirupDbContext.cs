using Girup.Application.Common.Interfaces;
using Girup.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Girup.Infrastructure.Persistence;

public class GirupDbContext : DbContext
{
    private readonly ICurrentTenant _currentTenant;

    public GirupDbContext(DbContextOptions<GirupDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GirupDbContext).Assembly);

        // Filtro global multi-tenant: toda consulta é automaticamente restrita ao tenant atual,
        // evitando vazamento de dados entre lojas/empresas.
        modelBuilder.Entity<Product>().HasQueryFilter(p => p.TenantId == _currentTenant.TenantId);

        base.OnModelCreating(modelBuilder);
    }
}
