using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Review;

public class GetAllReviewQueryHandler : IRequestHandler<GetAllReviewQuery, List<ReviewResponse>>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public GetAllReviewQueryHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ReviewResponse>> Handle(GetAllReviewQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<ReviewResponse>>(items);
    }
}
