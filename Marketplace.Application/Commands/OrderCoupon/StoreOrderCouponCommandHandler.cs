using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.OrderCoupon;

public class StoreOrderCouponCommandHandler : IRequestHandler<StoreOrderCouponCommand, Guid>
{
    private readonly IOrderCouponRepository _repository;
    private readonly IMapper _mapper;

    public StoreOrderCouponCommandHandler(IOrderCouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreOrderCouponCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.OrderCoupon>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

