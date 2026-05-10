using OrcaFlow.Domain.Enums;

namespace OrcaFlow.Domain.Entities;

public class QuoteActivity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuoteId { get; set; }
    public Quote Quote { get; set; } = default!;
    public string Description { get; set; } = default!;
    public QuoteActivityType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? UserId { get; set; }
}
