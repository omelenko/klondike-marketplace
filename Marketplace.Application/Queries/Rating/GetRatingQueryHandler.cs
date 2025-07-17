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
        try
        {
            var item = await _repository.GetByIdAsync(
                request.Id,
                cancellationToken,
                includes: new System.Linq.Expressions.Expression<Func<Domain.Entities.Rating, object>>[] {
                    r => r.Product,
                    r => r.User
                });

            if (item == null)
            {
                Console.WriteLine($"Rating with ID {request.Id} not found");
                return null;
            }

            var response = _mapper.Map<RatingResponse>(item);
            Console.WriteLine($"Rating found: {response.Id}");
            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetRatingQueryHandler: {ex.Message}");
            throw;
        }
    }
}
