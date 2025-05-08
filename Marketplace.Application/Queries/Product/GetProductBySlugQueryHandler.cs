using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public class GetProductBySlugQueryHandler : IRequestHandler<GetProductBySlugQuery, ProductResponse>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public GetProductBySlugQueryHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductResponse> Handle(GetProductBySlugQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetBySlugAsync(request.Slug, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<ProductResponse>(item);
    }
}
