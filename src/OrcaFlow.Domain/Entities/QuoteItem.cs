using OrcaFlow.Domain.Exceptions;

namespace OrcaFlow.Domain.Entities;

public class QuoteItem : BaseEntity
{
    public Guid QuoteId { get; private set; }
    public Guid? ProductId { get; private set; }
    public string ProductName { get; private set; } = default!;
    public string? Description { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; } = "un";
    public decimal DiscountPercent { get; private set; } = 0;
    public int SortOrder { get; private set; }

    public decimal TotalPrice => (UnitPrice * Quantity) * (1 - DiscountPercent / 100);

    private QuoteItem() { }

    internal static QuoteItem Create(Guid quoteId, Guid? productId, string productName,
        decimal unitPrice, decimal quantity, string unit, decimal discountPercent = 0, string? description = null)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be greater than zero.");
        if (unitPrice < 0) throw new DomainException("Unit price cannot be negative.");
        if (discountPercent < 0 || discountPercent > 100) throw new DomainException("Discount must be between 0 and 100.");

        return new QuoteItem
        {
            QuoteId = quoteId,
            ProductId = productId,
            ProductName = productName.Trim(),
            Description = description?.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity,
            Unit = unit,
            DiscountPercent = discountPercent
        };
    }

    internal void Update(decimal quantity, decimal unitPrice, decimal discountPercent)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be greater than zero.");
        if (unitPrice < 0) throw new DomainException("Unit price cannot be negative.");

        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountPercent = discountPercent;
        SetUpdated();
    }
}
