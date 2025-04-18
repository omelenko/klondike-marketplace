using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Rating;

public class GetRatingQueryHandler : IRequestHandler<GetRatingQuery, RatingResponse>
{
    private readonly IRatingRepository _repository;
    private readonly IMapper _mapper;

    public GetRatingQueryHandler(IRatingRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<RatingResponse> Handle(GetRatingQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<RatingResponse>(item);
    }
}
