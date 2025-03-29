using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Coupon;

public class GetAllCouponQueryHandler : IRequestHandler<GetAllCouponQuery, List<CouponResponse>>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

    public GetAllCouponQueryHandler(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CouponResponse>> Handle(GetAllCouponQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<CouponResponse>>(items);
    }
}
