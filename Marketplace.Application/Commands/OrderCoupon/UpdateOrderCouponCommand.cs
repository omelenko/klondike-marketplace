using MediatR;

namespace Marketplace.Application.Commands.OrderCoupon;

public record UpdateOrderCouponCommand(
    Guid Id,
    Guid? OrderId,
    Guid? CouponId
) : IRequest<Unit>;