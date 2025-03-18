using FluentValidation;
using Marketplace.Application.Commands.Order;

namespace Marketplace.Application.Validators;

public class StoreOrderRequestValidator : AbstractValidator<StoreOrderCommand>
{
    public StoreOrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Ідентифікатор клієнта не може бути пустим.");

        RuleFor(x => x.TotalPriceCurrency)
            .NotEmpty().WithMessage("Валюта загальної суми не може бути пустою.")
            .MaximumLength(10).WithMessage("Валюта загальної суми не може перевищувати 10 символів.");

        RuleFor(x => x.TotalPriceAmount)
            .NotEmpty().WithMessage("Сума замовлення не може бути пустою.")
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми замовлення (наприклад: 123.45).");

        RuleFor(x => x.ShippingAddressId)
            .NotEmpty().WithMessage("Ідентифікатор адреси доставки не може бути пустим.");

        RuleFor(x => x.ShippingMethodId)
            .NotEmpty().WithMessage("Ідентифікатор методу доставки не може бути пустим.");
    }
}

public class UpdateOrderRequestValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Ідентифікатор клієнта не може бути пустим.")
            .When(x => x.CustomerId.HasValue);

        RuleFor(x => x.TotalPriceCurrency)
            .MaximumLength(10).WithMessage("Валюта загальної суми не може перевищувати 10 символів.")
            .When(x => !string.IsNullOrEmpty(x.TotalPriceCurrency));

        RuleFor(x => x.TotalPriceAmount)
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми замовлення (наприклад: 123.45).")
            .When(x => !string.IsNullOrEmpty(x.TotalPriceAmount));

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Невірний статус замовлення.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.ShippingAddressId)
            .NotEmpty().WithMessage("Ідентифікатор адреси доставки не може бути пустим.")
            .When(x => x.ShippingAddressId.HasValue);

        RuleFor(x => x.ShippingMethodId)
            .NotEmpty().WithMessage("Ідентифікатор методу доставки не може бути пустим.")
            .When(x => x.ShippingMethodId.HasValue);
    }
}

