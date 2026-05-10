using AutoMapper;
using FluentValidation;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Exceptions;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Clients.Commands;

// ── Create ────────────────────────────────────────────────────────────────────
public record CreateClientCommand(string Name, string Email, string? CompanyName,
    string? Phone, string? Document, string? Notes) : IRequest<ClientDto>;

public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator(IClientRepository clients)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200)
            .MustAsync(async (email, ct) => !await clients.EmailExistsAsync(email))
            .WithMessage("Email already registered.");
    }
}

public class CreateClientHandler : IRequestHandler<CreateClientCommand, ClientDto>
{
    private readonly IClientRepository _clients;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateClientHandler(IClientRepository clients, IUnitOfWork uow, IMapper mapper)
    { _clients = clients; _uow = uow; _mapper = mapper; }

    public async Task<ClientDto> Handle(CreateClientCommand req, CancellationToken ct)
    {
        var client = Domain.Entities.Client.Create(req.Name, req.Email, req.CompanyName, req.Phone, req.Document, req.Notes);
        await _clients.AddAsync(client, ct);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ClientDto>(client);
    }
}

// ── Update ─────────────────────────────────────────────────────────────────────
public record UpdateClientCommand(Guid Id, string Name, string Email, string? CompanyName,
    string? Phone, string? Document, string? Notes) : IRequest<ClientDto>;

public class UpdateClientHandler : IRequestHandler<UpdateClientCommand, ClientDto>
{
    private readonly IClientRepository _clients;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateClientHandler(IClientRepository clients, IUnitOfWork uow, IMapper mapper)
    { _clients = clients; _uow = uow; _mapper = mapper; }

    public async Task<ClientDto> Handle(UpdateClientCommand req, CancellationToken ct)
    {
        var client = await _clients.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Client), req.Id);

        client.Update(req.Name, req.Email, req.CompanyName, req.Phone, req.Document, req.Notes);
        _clients.Update(client);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ClientDto>(client);
    }
}

// ── Delete ─────────────────────────────────────────────────────────────────────
public record DeleteClientCommand(Guid Id) : IRequest;

public class DeleteClientHandler : IRequestHandler<DeleteClientCommand>
{
    private readonly IClientRepository _clients;
    private readonly IUnitOfWork _uow;

    public DeleteClientHandler(IClientRepository clients, IUnitOfWork uow)
    { _clients = clients; _uow = uow; }

    public async Task Handle(DeleteClientCommand req, CancellationToken ct)
    {
        var client = await _clients.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Client), req.Id);
        client.SoftDelete();
        _clients.Update(client);
        await _uow.SaveChangesAsync(ct);
    }
}
