using FluentValidation;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;
using Marketplace.Application.Commands.Company;

namespace Marketplace.Application.Validators;

public class StoreCompanyRequestValidator : AbstractValidator<StoreCompanyCommand>
{
    public StoreCompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ім'я не може бути пустим.")
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithName("Slug");

        RuleFor(x => x.ContactEmail)
            .MustBeValueObject(value => new Email(value))
            .WithName("ContactEmail");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.");

        RuleFor(x => x.ImageUrl)
            .MustBeValueObject(value => new Url(value))
            .WithName("ImageUrl");

        RuleFor(x => x.ContactPhone)
            .MustBeValueObject(value => new Phone(value))
            .WithName("ContactPhone");

        RuleFor(x => x.AddressRegion)
            .MaximumLength(100).WithMessage("Регіон не може перевищувати 100 символів.")
            .NotEmpty().WithMessage("Регіон не може бути пустим.");
        RuleFor(x => x.AddressCity)
            .MaximumLength(100).WithMessage("Місто не може перевищувати 100 символів.")
            .NotEmpty().WithMessage("Місто не може бути пустим.");
        RuleFor(x => x.AddressStreet)
            .MaximumLength(200).WithMessage("Вулиця не може перевищувати 200 символів.")
            .NotEmpty().WithMessage("Вулиця не може бути пустою.");
        RuleFor(x => x.AddressPostalCode)
            .MaximumLength(20).WithMessage("Поштовий індекс не може перевищувати 20 символів.")
            .Must(ValidationExtensions.BeAValidPostalCode).WithMessage("Неправильний поштовий індекс.")
            .NotEmpty().WithMessage("Поштовий індекс не може бути пустим");

        RuleFor(x => x.MetaTitle)
            .MaximumLength(100).WithMessage("Мета-заголовок не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaTitle));

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));

        RuleFor(x => x.MetaDescription)
            .MaximumLength(300).WithMessage("Мета-опис не має перевищувати 300 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaDescription));
    }
}

public class UpdateCompanyRequestValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .When(x => !string.IsNullOrEmpty(x.Slug));

        RuleFor(x => x.ContactEmail)
            .MustBeValueObject(value => new Email(value))
            .WithName("ContactEmail")
            .When(x => !string.IsNullOrEmpty(x.ContactEmail));

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ImageUrl)
            .MustBeValueObject(value => new Url(value))
            .WithName("ImageUrl")
            .When(x => !string.IsNullOrEmpty(x.ImageUrl));

        RuleFor(x => x.ContactPhone)
            .MustBeValueObject(value => new Phone(value))
            .WithName("ContactPhone")
            .When(x => !string.IsNullOrEmpty(x.ContactPhone));

        RuleFor(x => x.MetaTitle)
            .MaximumLength(100).WithMessage("Мета-заголовок не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaTitle));

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));

        RuleFor(x => x.MetaDescription)
            .MaximumLength(300).WithMessage("Мета-опис не має перевищувати 300 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaDescription));
    }
}