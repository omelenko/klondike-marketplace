using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public record DeleteCouponCommand(Guid Id) : IRequest<bool>;
