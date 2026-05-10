using AutoMapper;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Exceptions;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Clients.Queries;

public record GetAllClientsQuery(bool ActiveOnly = true) : IRequest<IEnumerable<ClientDto>>;

public class GetAllClientsHandler : IRequestHandler<GetAllClientsQuery, IEnumerable<ClientDto>>
{
    private readonly IClientRepository _clients;
    private readonly IMapper _mapper;

    public GetAllClientsHandler(IClientRepository clients, IMapper mapper)
    { _clients = clients; _mapper = mapper; }

    public async Task<IEnumerable<ClientDto>> Handle(GetAllClientsQuery req, CancellationToken ct)
    {
        var clients = req.ActiveOnly
            ? await _clients.GetActiveClientsAsync(ct)
            : await _clients.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ClientDto>>(clients.Where(c => !c.IsDeleted));
    }
}

public record GetClientByIdQuery(Guid Id) : IRequest<ClientDto>;

public class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, ClientDto>
{
    private readonly IClientRepository _clients;
    private readonly IMapper _mapper;

    public GetClientByIdHandler(IClientRepository clients, IMapper mapper)
    { _clients = clients; _mapper = mapper; }

    public async Task<ClientDto> Handle(GetClientByIdQuery req, CancellationToken ct)
    {
        var client = await _clients.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Client), req.Id);
        return _mapper.Map<ClientDto>(client);
    }
}

public record SearchClientsQuery(string Term) : IRequest<IEnumerable<ClientSummaryDto>>;

public class SearchClientsHandler : IRequestHandler<SearchClientsQuery, IEnumerable<ClientSummaryDto>>
{
    private readonly IClientRepository _clients;
    private readonly IMapper _mapper;

    public SearchClientsHandler(IClientRepository clients, IMapper mapper)
    { _clients = clients; _mapper = mapper; }

    public async Task<IEnumerable<ClientSummaryDto>> Handle(SearchClientsQuery req, CancellationToken ct)
    {
        var clients = await _clients.SearchAsync(req.Term, ct);
        return _mapper.Map<IEnumerable<ClientSummaryDto>>(clients);
    }
}
