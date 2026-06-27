using Girup.Domain.Common;

namespace Girup.Domain.Catalog;

/// <summary>
/// Produto do catálogo. Exemplo de agregado para demonstrar a estrutura;
/// será expandido conforme a Visão do Produto (estoque, custo médio, etc.).
/// </summary>
public class Product : BaseEntity, ITenantOwned, IAuditable
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Barcode { get; private set; }
    public decimal CostPrice { get; private set; }
    public decimal SalePrice { get; private set; }
    public decimal AverageCost { get; private set; }
    public int MinimumStock { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Construtor exigido pelo EF Core.
    private Product() { }

    public Product(Guid tenantId, string name, decimal costPrice, decimal salePrice,
        string? barcode = null, int minimumStock = 0)
    {
        TenantId = tenantId;
        Name = name;
        CostPrice = costPrice;
        SalePrice = salePrice;
        AverageCost = costPrice;
        Barcode = barcode;
        MinimumStock = minimumStock;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
