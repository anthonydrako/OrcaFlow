namespace OrcaFlow.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? SKU { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Unit { get; private set; } = "un";
    public string? Category { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Product() { }

    public static Product Create(string name, decimal unitPrice, string? description = null,
        string? sku = null, string unit = "un", string? category = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Domain.Exceptions.DomainException("Product name is required.");
        if (unitPrice < 0)
            throw new Domain.Exceptions.DomainException("Unit price cannot be negative.");

        return new Product
        {
            Name = name.Trim(),
            UnitPrice = unitPrice,
            Description = description?.Trim(),
            SKU = sku?.Trim().ToUpperInvariant(),
            Unit = unit,
            Category = category?.Trim()
        };
    }

    public void Update(string name, decimal unitPrice, string? description, string? sku, string unit, string? category)
    {
        if (unitPrice < 0)
            throw new Domain.Exceptions.DomainException("Unit price cannot be negative.");

        Name = name.Trim();
        UnitPrice = unitPrice;
        Description = description?.Trim();
        SKU = sku?.Trim().ToUpperInvariant();
        Unit = unit;
        Category = category?.Trim();
        SetUpdated();
    }

    public void Deactivate() { IsActive = false; SetUpdated(); }
    public void Activate() { IsActive = true; SetUpdated(); }
}
