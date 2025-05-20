using FluentValidation;
using Marketplace.Application.Commands.Category;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

public class StoreCategoryRequestValidator : AbstractValidator<StoreCategoryCommand>
{
    public StoreCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ім'я не може бути пустим.")
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithName("Slug");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.");

        RuleFor(x => x.Image)
            .MustBeValueObject(value => new Url(value))
            .WithName("Image")
            .When(x => !string.IsNullOrEmpty(x.Image));

        RuleFor(x => x.MetaTitle)
            .NotEmpty().WithMessage("Мета-заголовок не може бути пустим.")
            .MaximumLength(100).WithMessage("Мета-заголовок не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaTitle));

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));

        RuleFor(x => x.MetaDescription)
            .NotEmpty().WithMessage("Мета-опис не може бути пустим.")
            .MaximumLength(300).WithMessage("Мета-опис не має перевищувати 300 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaDescription));
    }
}

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .When(x => !string.IsNullOrEmpty(x.Slug));

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Image)
            .MustBeValueObject(value => new Url(value))
            .WithName("Image")
            .When(x => !string.IsNullOrEmpty(x.Image));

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
