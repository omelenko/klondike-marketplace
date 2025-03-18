using FluentValidation;
using Marketplace.Application.Commands.OrderCoupon;

namespace Marketplace.Application.Validators;

public class StoreOrderCouponRequestValidator : AbstractValidator<StoreOrderCouponCommand>
{
    public StoreOrderCouponRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.");

        RuleFor(x => x.CouponId)
            .NotEmpty().WithMessage("Ідентифікатор купону не може бути пустим.");
    }
}

public class UpdateOrderCouponRequestValidator : AbstractValidator<UpdateOrderCouponCommand>
{
    public UpdateOrderCouponRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.")
            .When(x => x.OrderId.HasValue);

        RuleFor(x => x.CouponId)
            .NotEmpty().WithMessage("Ідентифікатор купону не може бути пустим.")
            .When(x => x.CouponId.HasValue);
    }
}

