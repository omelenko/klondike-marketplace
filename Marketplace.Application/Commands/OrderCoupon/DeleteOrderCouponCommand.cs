using MediatR;

namespace Marketplace.Application.Commands.OrderCoupon;

public record DeleteOrderCouponCommand(Guid Id) : IRequest<bool>;
