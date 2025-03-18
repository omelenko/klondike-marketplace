using MediatR;

namespace Marketplace.Application.Commands.OrderCoupon;

public record StoreOrderCouponCommand(
    Guid OrderId,
    Guid CouponId
) : IRequest<Guid>;

