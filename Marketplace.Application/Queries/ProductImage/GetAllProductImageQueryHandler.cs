using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public class GetAllProductImageQueryHandler : IRequestHandler<GetAllProductImageQuery, List<ProductImageResponse>>
{
    private readonly IProductImageRepository _repository;
    private readonly IMapper _mapper;

    public GetAllProductImageQueryHandler(IProductImageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductImageResponse>> Handle(GetAllProductImageQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<ProductImageResponse>>(items);
    }
}
