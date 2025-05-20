using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderCoupon;

public class GetAllOrderCouponQueryHandler :
    PaginatedQueryHandler<GetAllOrderCouponQuery, Domain.Entities.OrderCoupon, OrderCouponResponse>,
    IRequestHandler<GetAllOrderCouponQuery, PaginatedResponse<OrderCouponResponse>>
{
    private readonly IOrderCouponRepository _repository;

    public GetAllOrderCouponQueryHandler(
        IOrderCouponRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<OrderCouponResponse>> Handle(GetAllOrderCouponQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.OrderCoupon, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Order.Status.ToString().Contains(request.Filter) ||
                    a.Order.TotalPrice.Amount.ToString().Contains(request.Filter) ||
                    a.Coupon.Code.Contains(request.Filter) ||
                    a.Coupon.Discount.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderCoupon, object>>[] {
                oc => oc.Order,
                oc => oc.Coupon
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "ordercoupons");
    }
}
