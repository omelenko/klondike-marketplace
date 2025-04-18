using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Review;

public class GetReviewQueryHandler : IRequestHandler<GetReviewQuery, ReviewResponse>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public GetReviewQueryHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ReviewResponse> Handle(GetReviewQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<ReviewResponse>(item);
    }
}
