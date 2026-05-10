using AutoMapper;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Domain.Exceptions;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Quotes.Queries;

public record GetQuoteByIdQuery(Guid Id) : IRequest<QuoteDto>;

public class GetQuoteByIdHandler : IRequestHandler<GetQuoteByIdQuery, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IMapper _mapper;

    public GetQuoteByIdHandler(IQuoteRepository quotes, IMapper mapper)
    { _quotes = quotes; _mapper = mapper; }

    public async Task<QuoteDto> Handle(GetQuoteByIdQuery req, CancellationToken ct)
    {
        var quote = await _quotes.GetWithDetailsAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Quote), req.Id);
        return _mapper.Map<QuoteDto>(quote);
    }
}

public record GetAllQuotesQuery(QuoteStatus? Status = null) : IRequest<IEnumerable<QuoteSummaryDto>>;

public class GetAllQuotesHandler : IRequestHandler<GetAllQuotesQuery, IEnumerable<QuoteSummaryDto>>
{
    private readonly IQuoteRepository _quotes;
    private readonly IMapper _mapper;

    public GetAllQuotesHandler(IQuoteRepository quotes, IMapper mapper)
    { _quotes = quotes; _mapper = mapper; }

    public async Task<IEnumerable<QuoteSummaryDto>> Handle(GetAllQuotesQuery req, CancellationToken ct)
    {
        IEnumerable<Domain.Entities.Quote> quotes;
        if (req.Status.HasValue)
            quotes = await _quotes.GetByStatusAsync(req.Status.Value, ct);
        else
            quotes = await _quotes.GetAllAsync(ct);

        return _mapper.Map<IEnumerable<QuoteSummaryDto>>(quotes.Where(q => !q.IsDeleted));
    }
}

public record GetQuoteByTokenQuery(string Token) : IRequest<QuoteDto>;

public class GetQuoteByTokenHandler : IRequestHandler<GetQuoteByTokenQuery, QuoteDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetQuoteByTokenHandler(IQuoteRepository quotes, IUnitOfWork uow, IMapper mapper)
    { _quotes = quotes; _uow = uow; _mapper = mapper; }

    public async Task<QuoteDto> Handle(GetQuoteByTokenQuery req, CancellationToken ct)
    {
        var quote = await _quotes.GetByViewTokenAsync(req.Token, ct)
            ?? throw new NotFoundException("Quote", req.Token);

        quote.MarkViewed();
        _quotes.Update(quote);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<QuoteDto>(quote);
    }
}
