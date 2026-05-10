using AutoMapper;
using FluentValidation;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Exceptions;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Quotes.Commands;

// ── Create Quote ──────────────────────────────────────────────────────────────
public record CreateQuoteCommand(
    Guid ClientId,
    DateTime ValidUntil,
    string? Notes,
    string? TermsAndConditions,
    string? SalesPersonId
) : IRequest<QuoteDto>;

public class CreateQuoteValidator : AbstractValidator<CreateQuoteCommand>
{
    public CreateQuoteValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty().WithMessage("Client is required.");
        RuleFor(x => x.ValidUntil).GreaterThan(DateTime.UtcNow.Date).WithMessage("Valid until must be a future date.");
    }
}

public class CreateQuoteHandler : IRequestHandler<CreateQuoteCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IClientRepository _clients;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateQuoteHandler(IQuoteRepository quotes, IClientRepository clients, IUnitOfWork uow, IMapper mapper)
    {
        _quotes = quotes; _clients = clients; _uow = uow; _mapper = mapper;
    }

    public async Task<QuoteDto> Handle(CreateQuoteCommand req, CancellationToken ct)
    {
        var client = await _clients.GetByIdAsync(req.ClientId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Client), req.ClientId);

        var number = await _quotes.GenerateNextNumberAsync(ct);
        var quote = Domain.Entities.Quote.Create(req.ClientId, req.ValidUntil, number,
            req.SalesPersonId, req.Notes, req.TermsAndConditions);

        await _quotes.AddAsync(quote, ct);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Add Item ──────────────────────────────────────────────────────────────────
public record AddQuoteItemCommand(
    Guid QuoteId,
    Guid? ProductId,
    string ProductName,
    decimal UnitPrice,
    decimal Quantity,
    string Unit,
    decimal DiscountPercent,
    string? Description
) : IRequest<QuoteDto>;

public class AddQuoteItemValidator : AbstractValidator<AddQuoteItemCommand>
{
    public AddQuoteItemValidator()
    {
        RuleFor(x => x.QuoteId).NotEmpty();
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.DiscountPercent).InclusiveBetween(0, 100);
    }
}

public class AddQuoteItemHandler : IRequestHandler<AddQuoteItemCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AddQuoteItemHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(AddQuoteItemCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);

        quote.AddItem(req.ProductId ?? Guid.Empty, req.ProductName, req.UnitPrice,
            req.Quantity, req.Unit, req.DiscountPercent, req.Description);

        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Send Quote ────────────────────────────────────────────────────────────────
public record SendQuoteCommand(Guid QuoteId) : IRequest<QuoteDto>;

public class SendQuoteHandler : IRequestHandler<SendQuoteCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SendQuoteHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(SendQuoteCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);

        quote.Send();
        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Win/Lose Quote ────────────────────────────────────────────────────────────
public record CloseQuoteCommand(Guid QuoteId, bool Won, string? Reason) : IRequest<QuoteDto>;

public class CloseQuoteHandler : IRequestHandler<CloseQuoteCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CloseQuoteHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(CloseQuoteCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);

        if (req.Won) quote.Win(req.Reason);
        else quote.Lose(req.Reason);

        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Apply Discount ─────────────────────────────────────────────────────────────
public record ApplyDiscountCommand(Guid QuoteId, decimal DiscountPercent, decimal DiscountAmount) : IRequest<QuoteDto>;

public class ApplyDiscountHandler : IRequestHandler<ApplyDiscountCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ApplyDiscountHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(ApplyDiscountCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);

        quote.ApplyDiscount(req.DiscountPercent, req.DiscountAmount);
        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Remove Item ───────────────────────────────────────────────────────────────
public record RemoveQuoteItemCommand(Guid QuoteId, Guid ItemId) : IRequest<QuoteDto>;

public class RemoveQuoteItemHandler : IRequestHandler<RemoveQuoteItemCommand, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public RemoveQuoteItemHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(RemoveQuoteItemCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);

        quote.RemoveItem(req.ItemId);
        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        var saved = await _quotes.GetWithDetailsAsync(quote.Id, ct);
        return _mapper.Map<QuoteDto>(saved);
    }
}

// ── Delete Quote ──────────────────────────────────────────────────────────────
public record DeleteQuoteCommand(Guid QuoteId) : IRequest;

public class DeleteQuoteHandler : IRequestHandler<DeleteQuoteCommand>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;

    public DeleteQuoteHandler(IQuoteRepository quotes, IUnitOfWork uow)
    { _quotes = quotes; _uow = uow; }

    public async Task Handle(DeleteQuoteCommand req, CancellationToken ct)
    {
        var quote = await _quotes.GetByIdAsync(req.QuoteId, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.QuoteId);
        quote.SoftDelete();
        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);
    }
}
