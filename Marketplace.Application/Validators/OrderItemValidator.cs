using FluentValidation;
using Marketplace.Application.Commands.OrderItem;

namespace Marketplace.Application.Validators;

public class StoreOrderItemRequestValidator : AbstractValidator<StoreOrderItemCommand>
{
    public StoreOrderItemRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.");

        //RuleFor(x => x.Quantity)
        //    .GreaterThan(0).WithMessage("Кількість має бути більшою за нуль.");

        RuleFor(x => x.PriceCurrency)
            .NotEmpty().WithMessage("Валюта ціни не може бути пустою.")
            .MaximumLength(10).WithMessage("Валюта ціни не може перевищувати 10 символів.");

        RuleFor(x => x.PriceAmount)
            .NotEmpty().WithMessage("Сума ціни не може бути пустою.")
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми ціни (наприклад: 123.45).");
    }
}

public class UpdateOrderItemRequestValidator : AbstractValidator<UpdateOrderItemCommand>
{
    public UpdateOrderItemRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.")
            .When(x => x.OrderId.HasValue);

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.")
            .When(x => x.ProductId.HasValue);

        //RuleFor(x => x.Quantity)
        //    .GreaterThan(0).WithMessage("Кількість має бути більшою за нуль.")
        //    .When(x => x.Quantity.HasValue);

        RuleFor(x => x.PriceCurrency)
            .NotEmpty().WithMessage("Валюта ціни не може бути пустою.")
            .MaximumLength(10).WithMessage("Валюта ціни не може перевищувати 10 символів.")
            .When(x => !string.IsNullOrEmpty(x.PriceCurrency));

        RuleFor(x => x.PriceAmount)
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми ціни (наприклад: 123.45).")
            .When(x => !string.IsNullOrEmpty(x.PriceAmount));
    }
}
