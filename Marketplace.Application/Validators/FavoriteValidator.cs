using FluentValidation;
using Marketplace.Application.Commands.Favorite;
using Marketplace.Application.Extensions;

namespace Marketplace.Application.Validators;

public class StoreFavoriteRequestValidator : AbstractValidator<StoreFavoriteCommand>
{
    public StoreFavoriteRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.Region)
            .NotEmpty().WithMessage("Регіон не може бути пустим.")
            .MaximumLength(100).WithMessage("Регіон не має перевищувати 100 символів.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("Місто не може бути пустим.")
            .MaximumLength(100).WithMessage("Місто не має перевищувати 100 символів.");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Вулиця не може бути пустою.")
            .MaximumLength(200).WithMessage("Вулиця не має перевищувати 200 символів.");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Поштовий код не може бути пустим.")
            .Must(ValidationExtensions.BeAValidPostalCode).WithMessage("Неправильний поштовий індекс.");
    }
}

public class UpdateFavoriteRequestValidator : AbstractValidator<UpdateFavoriteCommand>
{
    public UpdateFavoriteRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.")
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.Region)
            .MaximumLength(100).WithMessage("Регіон не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Region));

        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("Місто не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.Street)
            .MaximumLength(200).WithMessage("Вулиця не має перевищувати 200 символів.")
            .When(x => !string.IsNullOrEmpty(x.Street));

        RuleFor(x => x.PostalCode)
            .Must(ValidationExtensions.BeAValidPostalCode).WithMessage("Неправильний поштовий індекс.")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));
    }
}
