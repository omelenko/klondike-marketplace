using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public class GetCategoryBySlugQueryHandler : IRequestHandler<GetCategoryBySlugQuery, CategoryResponse>
{
    private readonly ICategoryRepository _repository;
    private readonly IMapper _mapper;

    public GetCategoryBySlugQueryHandler(ICategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CategoryResponse> Handle(GetCategoryBySlugQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetBySlugAsync(request.Slug, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<CategoryResponse>(item);
    }
}
