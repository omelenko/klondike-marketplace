using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.OrderCoupon;

public class GetOrderCouponQueryHandler : IRequestHandler<GetOrderCouponQuery, OrderCouponResponse>
{
    private readonly IOrderCouponRepository _repository;
    private readonly IMapper _mapper;

    public GetOrderCouponQueryHandler(IOrderCouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrderCouponResponse> Handle(GetOrderCouponQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<OrderCouponResponse>(item);
    }
}
