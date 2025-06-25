using FluentValidation;
using Marketplace.Application.Commands.Order;

namespace Marketplace.Application.Validators;

public class UpdateOrderWithItemsValidator : AbstractValidator<UpdateOrderWithItemsCommand>
{
    public UpdateOrderWithItemsValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Невірний статус замовлення.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.PaymentStatus)
            .IsInEnum().WithMessage("Невірний статус платежу.")
            .When(x => x.PaymentStatus.HasValue);

        RuleFor(x => x.ShippingAddress)
            .MaximumLength(500).WithMessage("Адреса доставки не може перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.ShippingAddress));

        RuleFor(x => x.TrackingNumber)
            .MaximumLength(100).WithMessage("Номер відстеження не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.TrackingNumber));

        RuleFor(x => x.ShippingMethod)
            .MaximumLength(100).WithMessage("Метод доставки не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.ShippingMethod));

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Примітки не можуть перевищувати 1000 символів.")
            .When(x => !string.IsNullOrEmpty(x.Notes));

        // Валідація товарів
        RuleForEach(x => x.Items)
            .SetValidator(new UpdateOrderItemDtoValidator())
            .When(x => x.Items != null);
    }
}

public class UpdateOrderItemDtoValidator : AbstractValidator<UpdateOrderItemDto>
{
    public UpdateOrderItemDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ідентифікатор товару не може бути пустим.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Кількість має бути більшою за нуль.");

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Ціна не може бути від'ємною.")
            .When(x => x.PriceAmount.HasValue);

        RuleFor(x => x.PriceCurrency)
            .MaximumLength(10).WithMessage("Валюта не може перевищувати 10 символів.")
            .When(x => !string.IsNullOrEmpty(x.PriceCurrency));
    }
}
