using AutoMapper;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Dashboard.Queries;

public record GetDashboardQuery : IRequest<DashboardDto>;

public class GetDashboardHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IQuoteRepository _quotes;
    private readonly IMapper _mapper;

    public GetDashboardHandler(IQuoteRepository quotes, IMapper mapper)
    { _quotes = quotes; _mapper = mapper; }

    public async Task<DashboardDto> Handle(GetDashboardQuery req, CancellationToken ct)
    {
        var stats = await _quotes.GetDashboardStatsAsync(ct);
        var allQuotes = await _quotes.GetAllAsync(ct);

        var active = allQuotes.Where(q => !q.IsDeleted).ToList();

        var recent = active
            .OrderByDescending(q => q.CreatedAt)
            .Take(10)
            .ToList();

        var pipeline = active
            .Where(q => q.Status == QuoteStatus.Sent || q.Status == QuoteStatus.Viewed)
            .OrderBy(q => q.ValidUntil)
            .Select(q => new PipelineItemDto(q.Id, q.Number, q.Client?.Name ?? "", q.Total, q.Status, q.ValidUntil))
            .ToList();

        return new DashboardDto(
            stats.TotalQuotes,
            stats.DraftCount,
            stats.SentCount,
            stats.WonCount,
            stats.LostCount,
            stats.TotalWonValue,
            stats.TotalPendingValue,
            stats.WinRate,
            _mapper.Map<IEnumerable<QuoteSummaryDto>>(recent),
            pipeline
        );
    }
}
