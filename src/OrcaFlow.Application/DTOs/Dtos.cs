using OrcaFlow.Domain.Enums;

namespace OrcaFlow.Application.DTOs;

public record ClientDto(
    Guid Id,
    string Name,
    string? CompanyName,
    string Email,
    string? Phone,
    string? Document,
    string? Notes,
    bool IsActive,
    DateTime CreatedAt,
    int QuoteCount
);

public record ClientSummaryDto(Guid Id, string Name, string? CompanyName, string Email);

public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    string? SKU,
    decimal UnitPrice,
    string Unit,
    string? Category,
    bool IsActive
);

public record QuoteItemDto(
    Guid Id,
    Guid? ProductId,
    string ProductName,
    string? Description,
    decimal UnitPrice,
    decimal Quantity,
    string Unit,
    decimal DiscountPercent,
    decimal TotalPrice
);

public record QuoteActivityDto(
    Guid Id,
    string Description,
    QuoteActivityType Type,
    DateTime OccurredAt
);

public record QuoteDto(
    Guid Id,
    string Number,
    Guid ClientId,
    string ClientName,
    string? ClientCompany,
    string ClientEmail,
    string? SalesPersonId,
    QuoteStatus Status,
    string StatusLabel,
    DateTime ValidUntil,
    decimal DiscountPercent,
    decimal DiscountAmount,
    decimal Subtotal,
    decimal TotalDiscount,
    decimal Total,
    string? Notes,
    string? InternalNotes,
    string? TermsAndConditions,
    DateTime? SentAt,
    DateTime? ViewedAt,
    DateTime? ClosedAt,
    string? CloseReason,
    string? ViewToken,
    IReadOnlyCollection<QuoteItemDto> Items,
    IReadOnlyCollection<QuoteActivityDto> Activities,
    DateTime CreatedAt,
    bool IsExpired
);

public record QuoteSummaryDto(
    Guid Id,
    string Number,
    string ClientName,
    string? ClientCompany,
    QuoteStatus Status,
    string StatusLabel,
    decimal Total,
    DateTime ValidUntil,
    DateTime CreatedAt,
    bool IsExpired
);

public record DashboardDto(
    int TotalQuotes,
    int DraftCount,
    int SentCount,
    int WonCount,
    int LostCount,
    decimal TotalWonValue,
    decimal TotalPendingValue,
    double WinRate,
    IEnumerable<QuoteSummaryDto> RecentQuotes,
    IEnumerable<PipelineItemDto> Pipeline
);

public record PipelineItemDto(
    Guid QuoteId,
    string Number,
    string ClientName,
    decimal Total,
    QuoteStatus Status,
    DateTime ValidUntil
);
