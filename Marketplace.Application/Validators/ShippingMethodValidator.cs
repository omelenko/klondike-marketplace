using FluentValidation;
using Marketplace.Application.Commands.ShippingMethod;

namespace Marketplace.Application.Validators;

public class StoreShippingMethodRequestValidator : AbstractValidator<StoreShippingMethodCommand>
{
    public StoreShippingMethodRequestValidator()
    {
        RuleFor(x => x.PriceCurrency)
            .NotEmpty().WithMessage("Валюта ціни не може бути пустою.")
            .MaximumLength(10).WithMessage("Валюта ціни не може перевищувати 10 символів.");

        RuleFor(x => x.PriceAmount)
            .NotEmpty().WithMessage("Сума ціни не може бути пустою.")
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми ціни (наприклад: 123.45).");

        //RuleFor(x => x.EstimatedDays)
        //    .GreaterThan(0).WithMessage("Приблизний час доставки має бути більшим за 0.");
    }
}

public class UpdateShippingMethodRequestValidator : AbstractValidator<UpdateShippingMethodCommand>
{
    public UpdateShippingMethodRequestValidator()
    {
        RuleFor(x => x.PriceCurrency)
            .MaximumLength(10).WithMessage("Валюта ціни не може перевищувати 10 символів.")
            .When(x => !string.IsNullOrEmpty(x.PriceCurrency));

        RuleFor(x => x.PriceAmount)
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми ціни (наприклад: 123.45).")
            .When(x => !string.IsNullOrEmpty(x.PriceAmount));

        //RuleFor(x => x.EstimatedDays)
        //    .GreaterThan(0).WithMessage("Приблизний час доставки має бути більшим за 0.")
        //    .When(x => x.EstimatedDays.HasValue);

        RuleFor(x => x.Name)
            .NotNull().WithMessage("Ім'я методу доставки не може бути null.")
            .When(x => x.Name.HasValue);
    }
}
