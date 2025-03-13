using FluentValidation;
using Marketplace.Application.Requests;
using Marketplace.Application.Extensions;

namespace Marketplace.Application.Validators;

public class StoreAddressRequestValidator : AbstractValidator<StoreAddressRequest>
{ 
    public StoreAddressRequestValidator()
    {
        RuleFor(x => x.Region)
            .MaximumLength(100).WithMessage("Регіон не може перевищувати 100 символів.")
            .NotEmpty().WithMessage("Регіон не може бути пустим.");
        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("Місто не може перевищувати 100 символів.")
            .NotEmpty().WithMessage("Місто не може бути пустим.");
        RuleFor(x => x.Street)
            .MaximumLength(200).WithMessage("Вулиця не може перевищувати 200 символів.")
            .NotEmpty().WithMessage("Вулиця не може бути пустою.");
        RuleFor(x => x.PostalCode)
            .MaximumLength(20).WithMessage("Поштовий індекс не може перевищувати 20 символів.")
            .Must(ValidationExtensions.BeAValidPostalCode).WithMessage("Неправильний поштовий індекс.")
            .NotEmpty().WithMessage("Поштовий індекс не може бути пустим");
    }
}

public class UpdateAddressRequestValidator : AbstractValidator<UpdateAddressRequest>
{
    public const byte MaxLength = 100;
    public const byte MaxLengthStreet = 200;
    public const byte MaxLengthPostalCode = 20;
    public UpdateAddressRequestValidator()
    {
        RuleFor(x => x.Region)
            .MaximumLength(100).WithMessage("Регіон не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Region));
        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("Місто не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.City));
        RuleFor(x => x.Street)
            .MaximumLength(200).WithMessage("Вулиця не може перевищувати 200 символів.")
            .When(x => !string.IsNullOrEmpty(x.Street));
        RuleFor(x => x.PostalCode)
            .MaximumLength(20).WithMessage("Поштовий індекс не може перевищувати 20 символів.")
            .Must(ValidationExtensions.BeAValidPostalCode).WithMessage("Неправильний поштовий індекс.")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));
    }
}
