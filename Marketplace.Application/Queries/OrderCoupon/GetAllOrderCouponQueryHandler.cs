using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.OrderCoupon;

public class GetAllOrderCouponQueryHandler : IRequestHandler<GetAllOrderCouponQuery, List<OrderCouponResponse>>
{
    private readonly IOrderCouponRepository _repository;
    private readonly IMapper _mapper;

    public GetAllOrderCouponQueryHandler(IOrderCouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<OrderCouponResponse>> Handle(GetAllOrderCouponQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<OrderCouponResponse>>(items);
    }
}
