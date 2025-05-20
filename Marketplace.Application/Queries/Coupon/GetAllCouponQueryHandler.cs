using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Coupon;

public class GetAllCouponQueryHandler :
    PaginatedQueryHandler<GetAllCouponQuery, Domain.Entities.Coupon, CouponResponse>,
    IRequestHandler<GetAllCouponQuery, PaginatedResponse<CouponResponse>>
{
    private readonly ICouponRepository _repository;

    public GetAllCouponQueryHandler(
        ICouponRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CouponResponse>> Handle(GetAllCouponQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Coupon, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Code.Contains(request.Filter) ||
                    a.Discount.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "coupons");
    }
}
