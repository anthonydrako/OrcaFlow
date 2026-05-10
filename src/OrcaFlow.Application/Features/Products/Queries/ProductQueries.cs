using AutoMapper;
using MediatR;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Application.Features.Products.Queries;

public record GetAllProductsQuery(bool ActiveOnly = true) : IRequest<IEnumerable<ProductDto>>;

public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IProductRepository _products;
    private readonly IMapper _mapper;

    public GetAllProductsHandler(IProductRepository products, IMapper mapper)
    { _products = products; _mapper = mapper; }

    public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery req, CancellationToken ct)
    {
        var products = req.ActiveOnly
            ? await _products.GetActiveProductsAsync(ct)
            : await _products.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ProductDto>>(products.Where(p => !p.IsDeleted));
    }
}
