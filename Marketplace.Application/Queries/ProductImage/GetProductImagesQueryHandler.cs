using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, List<ProductImageResponse>>
{
    private readonly IProductImageRepository _repository;
    private readonly IMapper _mapper;

    public GetProductImagesQueryHandler(IProductImageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductImageResponse>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Зображення для продукту з ID {request.ProductId} не знайдено.");

        return _mapper.Map<List<ProductImageResponse>>(item);
    }
}
