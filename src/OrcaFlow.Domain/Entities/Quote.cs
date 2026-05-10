using OrcaFlow.Domain.Enums;
using OrcaFlow.Domain.Exceptions;

namespace OrcaFlow.Domain.Entities;

public class Quote : BaseEntity
{
    public string Number { get; private set; } = default!;
    public Guid ClientId { get; private set; }
    public Client Client { get; private set; } = default!;
    public string? SalesPersonId { get; private set; }
    public QuoteStatus Status { get; private set; } = QuoteStatus.Draft;
    public DateTime ValidUntil { get; private set; }
    public decimal DiscountPercent { get; private set; } = 0;
    public decimal DiscountAmount { get; private set; } = 0;
    public string? Notes { get; private set; }
    public string? InternalNotes { get; private set; }
    public string? TermsAndConditions { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? ViewedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public string? CloseReason { get; private set; }
    public string? ViewToken { get; private set; }

    private readonly List<QuoteItem> _items = new();
    public IReadOnlyCollection<QuoteItem> Items => _items.AsReadOnly();

    private readonly List<QuoteActivity> _activities = new();
    public IReadOnlyCollection<QuoteActivity> Activities => _activities.AsReadOnly();

    // Computed properties
    public decimal Subtotal => _items.Sum(i => i.TotalPrice);
    public decimal TotalDiscount => DiscountAmount + (Subtotal * DiscountPercent / 100);
    public decimal Total => Subtotal - TotalDiscount;

    private Quote() { }

    public static Quote Create(Guid clientId, DateTime validUntil, string number,
        string? salesPersonId = null, string? notes = null, string? termsAndConditions = null)
    {
        if (validUntil <= DateTime.UtcNow.Date)
            throw new DomainException("Valid until date must be in the future.");

        var quote = new Quote
        {
            ClientId = clientId,
            ValidUntil = validUntil,
            Number = number,
            SalesPersonId = salesPersonId,
            Notes = notes,
            TermsAndConditions = termsAndConditions,
            ViewToken = Guid.NewGuid().ToString("N")
        };

        return quote;
    }

    public QuoteItem AddItem(Guid productId, string productName, decimal unitPrice,
        decimal quantity, string unit, decimal discountPercent = 0, string? description = null)
    {
        GuardNotClosed();

        var item = QuoteItem.Create(Id, productId, productName, unitPrice, quantity, unit, discountPercent, description);
        _items.Add(item);
        SetUpdated();
        return item;
    }

    public void RemoveItem(Guid itemId)
    {
        GuardNotClosed();
        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException("Item not found in this quote.");
        _items.Remove(item);
        SetUpdated();
    }

    public void UpdateItem(Guid itemId, decimal quantity, decimal unitPrice, decimal discountPercent)
    {
        GuardNotClosed();
        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException("Item not found.");
        item.Update(quantity, unitPrice, discountPercent);
        SetUpdated();
    }

    public void ApplyDiscount(decimal percent = 0, decimal amount = 0)
    {
        GuardNotClosed();
        if (percent < 0 || percent > 100) throw new DomainException("Discount percent must be between 0 and 100.");
        if (amount < 0) throw new DomainException("Discount amount cannot be negative.");
        DiscountPercent = percent;
        DiscountAmount = amount;
        SetUpdated();
    }

    public void Send()
    {
        if (Status != QuoteStatus.Draft)
            throw new DomainException("Only draft quotes can be sent.");
        if (!_items.Any())
            throw new DomainException("Cannot send a quote with no items.");

        Status = QuoteStatus.Sent;
        SentAt = DateTime.UtcNow;
        SetUpdated();
        AddActivity("Quote sent to client.", QuoteActivityType.StatusChange);
    }

    public void MarkViewed()
    {
        if (ViewedAt is null)
        {
            ViewedAt = DateTime.UtcNow;
            AddActivity("Client viewed the quote.", QuoteActivityType.ClientAction);
            SetUpdated();
        }
    }

    public void Win(string? reason = null)
    {
        if (Status == QuoteStatus.Won || Status == QuoteStatus.Lost)
            throw new DomainException("Quote is already closed.");

        Status = QuoteStatus.Won;
        ClosedAt = DateTime.UtcNow;
        CloseReason = reason;
        SetUpdated();
        AddActivity($"Quote WON. {reason}", QuoteActivityType.StatusChange);
    }

    public void Lose(string? reason = null)
    {
        if (Status == QuoteStatus.Won || Status == QuoteStatus.Lost)
            throw new DomainException("Quote is already closed.");

        Status = QuoteStatus.Lost;
        ClosedAt = DateTime.UtcNow;
        CloseReason = reason;
        SetUpdated();
        AddActivity($"Quote LOST. Reason: {reason}", QuoteActivityType.StatusChange);
    }

    public void Revise()
    {
        if (Status == QuoteStatus.Won)
            throw new DomainException("Won quotes cannot be revised.");

        Status = QuoteStatus.Draft;
        SentAt = null;
        SetUpdated();
        AddActivity("Quote revised and returned to draft.", QuoteActivityType.StatusChange);
    }

    public void UpdateNotes(string? notes, string? internalNotes, string? terms)
    {
        Notes = notes;
        InternalNotes = internalNotes;
        TermsAndConditions = terms;
        SetUpdated();
    }

    private void AddActivity(string description, QuoteActivityType type)
    {
        _activities.Add(new QuoteActivity
        {
            QuoteId = Id,
            Description = description,
            Type = type,
            OccurredAt = DateTime.UtcNow
        });
    }

    private void GuardNotClosed()
    {
        if (Status == QuoteStatus.Won || Status == QuoteStatus.Lost)
            throw new DomainException("Closed quotes cannot be modified.");
    }
}
