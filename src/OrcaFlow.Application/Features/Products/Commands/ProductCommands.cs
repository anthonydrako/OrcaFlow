using AutoMapper;
using FluentValidation;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Exceptions;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Products.Commands;

public record CreateProductCommand(string Name, decimal UnitPrice, string? Description,
    string? SKU, string Unit, string? Category) : IRequest<ProductDto>;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
    }
}

public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductHandler(IProductRepository products, IUnitOfWork uow, IMapper mapper)
    { _products = products; _uow = uow; _mapper = mapper; }

    public async Task<ProductDto> Handle(CreateProductCommand req, CancellationToken ct)
    {
        var product = Domain.Entities.Product.Create(req.Name, req.UnitPrice, req.Description, req.SKU, req.Unit, req.Category);
        await _products.AddAsync(product, ct);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ProductDto>(product);
    }
}

public record UpdateProductCommand(Guid Id, string Name, decimal UnitPrice, string? Description,
    string? SKU, string Unit, string? Category) : IRequest<ProductDto>;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateProductHandler(IProductRepository products, IUnitOfWork uow, IMapper mapper)
    { _products = products; _uow = uow; _mapper = mapper; }

    public async Task<ProductDto> Handle(UpdateProductCommand req, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), req.Id);
        product.Update(req.Name, req.UnitPrice, req.Description, req.SKU, req.Unit, req.Category);
        _products.Update(product);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ProductDto>(product);
    }
}

public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public DeleteProductHandler(IProductRepository products, IUnitOfWork uow)
    { _products = products; _uow = uow; }

    public async Task Handle(DeleteProductCommand req, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), req.Id);
        product.SoftDelete();
        _products.Update(product);
        await _uow.SaveChangesAsync(ct);
    }
}

