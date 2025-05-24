using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public class GetProductImageQueryHandler : IRequestHandler<GetProductImageQuery, ProductImageResponse>
{
    private readonly IProductImageRepository _repository;
    private readonly IMapper _mapper;

    public GetProductImageQueryHandler(IProductImageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductImageResponse> Handle(GetProductImageQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Зображення для продукту з ID {request.Id} не знайдено.");

        return _mapper.Map<ProductImageResponse>(item);
    }
}
