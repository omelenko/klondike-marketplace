using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Coupon;

public class GetCouponQueryHandler : IRequestHandler<GetCouponQuery, CouponResponse>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

    public GetCouponQueryHandler(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CouponResponse> Handle(GetCouponQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<CouponResponse>(item);
    }
}
