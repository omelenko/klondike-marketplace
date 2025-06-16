using FluentValidation;
using Marketplace.Application.Commands.Coupon;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

public class StoreCouponRequestValidator : AbstractValidator<StoreCouponCommand>
{
    public StoreCouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Код не може бути пустим.")
            .MaximumLength(100).WithMessage("Код не має перевищувати 100 символів.");

        RuleFor(x => x.Discount)
            .GreaterThan(0).WithMessage("Знижка повинна бути більшою за нуль.")
            .LessThanOrEqualTo(100).WithMessage("Знижка не може перевищувати 100%."); // assuming it's percentage

        RuleFor(x => x.DiscountType)
            .IsInEnum().WithMessage("Невірний тип знижки.");

        //RuleFor(x => x.UsageLimit)
        //    .GreaterThan(0).WithMessage("Ліміт використання має бути більшим за нуль.")
        //    .When(x => x.UsageLimit.HasValue);

        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow).WithMessage("Дата закінчення не може бути в минулому.")
            .When(x => x.ExpiresAt.HasValue);
    }
}

public class UpdateCouponRequestValidator : AbstractValidator<UpdateCouponCommand>
{
    public UpdateCouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .MaximumLength(100).WithMessage("Код не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Code));

        RuleFor(x => x.Discount)
            .GreaterThan(0).WithMessage("Знижка повинна бути більшою за нуль.")
            .LessThanOrEqualTo(100).WithMessage("Знижка не може перевищувати 100%.") // assuming it's percentage
            .When(x => x.Discount.HasValue);

        RuleFor(x => x.DiscountType)
            .IsInEnum().WithMessage("Невірний тип знижки.")
            .When(x => x.DiscountType.HasValue);

        //RuleFor(x => x.UsageLimit)
        //    .GreaterThan(0).WithMessage("Ліміт використання має бути більшим за нуль.")
        //    .When(x => x.UsageLimit.HasValue);

        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow).WithMessage("Дата закінчення не може бути в минулому.")
            .When(x => x.ExpiresAt.HasValue);
    }
}
