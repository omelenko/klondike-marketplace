using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public record UpdateCouponCommand(
    Guid Id,
    string? Code,
    double? Discount,
    DiscountType? DiscountType,
    uint? UsageLimit,
    DateTime? ExpiresAt
) : IRequest<Unit>;
