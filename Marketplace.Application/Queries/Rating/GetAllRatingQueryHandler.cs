using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Rating;

public class GetAllRatingQueryHandler : IRequestHandler<GetAllRatingQuery, List<RatingResponse>>
{
    private readonly IRatingRepository _repository;
    private readonly IMapper _mapper;

    public GetAllRatingQueryHandler(IRatingRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<RatingResponse>> Handle(GetAllRatingQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<RatingResponse>>(items);
    }
}
