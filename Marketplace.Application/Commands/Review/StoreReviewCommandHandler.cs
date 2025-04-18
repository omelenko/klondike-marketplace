using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class StoreReviewCommandHandler : IRequestHandler<StoreReviewCommand, Guid>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public StoreReviewCommandHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreReviewCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Review>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

