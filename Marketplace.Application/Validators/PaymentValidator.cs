using FluentValidation;
using Marketplace.Application.Commands.Payment;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

public class StorePaymentRequestValidator : AbstractValidator<StorePaymentCommand>
{
    public StorePaymentRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Ідентифікатор замовлення не може бути пустим.");

        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Невірний метод оплати.");

        RuleFor(x => x.AmountCurrency)
            .NotEmpty().WithMessage("Валюта суми не може бути пустою.")
            .MaximumLength(10).WithMessage("Валюта суми не може перевищувати 10 символів.");

        RuleFor(x => x.AmountAmount)
            .NotEmpty().WithMessage("Сума не може бути пустою.")
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми (наприклад: 123.45).");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Невірний статус оплати.");
    }
}

public class UpdatePaymentRequestValidator : AbstractValidator<UpdatePaymentCommand>
{
    public UpdatePaymentRequestValidator()
    {
        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Невірний метод оплати.")
            .When(x => x.PaymentMethod.HasValue);

        RuleFor(x => x.AmountCurrency)
            .MaximumLength(10).WithMessage("Валюта суми не може перевищувати 10 символів.")
            .When(x => !string.IsNullOrEmpty(x.AmountCurrency));

        RuleFor(x => x.AmountAmount)
            .Matches(@"^\d+(\.\d{1,2})?$").WithMessage("Невірний формат суми (наприклад: 123.45).")
            .When(x => !string.IsNullOrEmpty(x.AmountAmount));

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Невірний статус оплати.")
            .When(x => x.Status.HasValue);
    }
}

