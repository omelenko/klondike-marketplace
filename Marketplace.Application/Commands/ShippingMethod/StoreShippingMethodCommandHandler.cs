using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public class StoreShippingMethodCommandHandler : IRequestHandler<StoreShippingMethodCommand, Guid>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;

    public StoreShippingMethodCommandHandler(IShippingMethodRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreShippingMethodCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.ShippingMethod>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

