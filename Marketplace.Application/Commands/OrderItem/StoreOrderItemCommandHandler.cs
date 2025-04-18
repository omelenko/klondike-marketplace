using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public class StoreOrderItemCommandHandler : IRequestHandler<StoreOrderItemCommand, Guid>
{
    private readonly IOrderItemRepository _repository;
    private readonly IMapper _mapper;

    public StoreOrderItemCommandHandler(IOrderItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreOrderItemCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.OrderItem>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

