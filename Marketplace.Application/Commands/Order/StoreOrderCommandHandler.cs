using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class StoreOrderCommandHandler : IRequestHandler<StoreOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public StoreOrderCommandHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreOrderCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Order>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

