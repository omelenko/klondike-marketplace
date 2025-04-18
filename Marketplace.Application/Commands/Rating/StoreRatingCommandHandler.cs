using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class StoreRatingCommandHandler : IRequestHandler<StoreRatingCommand, Guid>
{
    private readonly IRatingRepository _repository;
    private readonly IMapper _mapper;

    public StoreRatingCommandHandler(IRatingRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreRatingCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Rating>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

