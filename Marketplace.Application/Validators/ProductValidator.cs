using FluentValidation;
using Marketplace.Application.Commands.Product;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

public class StoreProductRequestValidator : AbstractValidator<StoreProductCommand>
{
    public StoreProductRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Ідентифікатор компанії не може бути пустим.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Назва не може бути пустою.")
            .MaximumLength(255).WithMessage("Назва не може перевищувати 255 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithMessage("Невірний формат Slug.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(1000).WithMessage("Опис не може перевищувати 1000 символів.");

        RuleFor(x => x.PriceCurrency)
            .IsInEnum().WithMessage("Невірна валюта ціни.");

        RuleFor(x => x.PriceAmount)
            .NotEmpty().WithMessage("Сума ціни не може бути пустою.");

        RuleFor(x => x.Stock)
            .GreaterThan((uint)0).WithMessage("Кількість на складі має бути більше за 0.");

        RuleFor(x => x.Sales)
            .GreaterThanOrEqualTo((uint)0).WithMessage("Кількість продажів не може бути від'ємною.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Ідентифікатор категорії не може бути пустим.");

        RuleFor(x => x.MetaTitle)
            .NotEmpty().WithMessage("Мета-заголовок не може бути пустим.")
            .MaximumLength(100).WithMessage("Мета-заголовок не може перевищувати 100 символів.");

        RuleFor(x => x.MetaDescription)
            .NotEmpty().WithMessage("Мета-опис не може бути пустим.")
            .MaximumLength(300).WithMessage("Мета-опис не може перевищувати 300 символів.");

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));
    }
}

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(255).WithMessage("Назва не може перевищувати 255 символів.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Опис не може перевищувати 1000 символів.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.PriceCurrency)
            .IsInEnum().WithMessage("Невірна валюта ціни.")
            .When(x => x.PriceCurrency.HasValue);

        RuleFor(x => x.PriceAmount)
            .GreaterThan(0).WithMessage("Сума ціни має бути більшою за 0.")
            .When(x => x.PriceAmount.HasValue);

        RuleFor(x => x.Stock)
            .GreaterThan((uint)0).WithMessage("Кількість на складі має бути більше за 0.")
            .When(x => x.Stock.HasValue);

        RuleFor(x => x.Sales)
            .GreaterThanOrEqualTo((uint)0).WithMessage("Кількість продажів не може бути від'ємною.")
            .When(x => x.Sales.HasValue);

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Ідентифікатор категорії не може бути пустим.")
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Невірний статус продукту.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.IsApproved)
            .NotNull().WithMessage("Статус затвердження не може бути null.")
            .When(x => x.IsApproved.HasValue);

        RuleFor(x => x.ApprovedAt)
            .NotEmpty().WithMessage("Дата затвердження не може бути пустою.")
            .When(x => x.ApprovedAt.HasValue);

        RuleFor(x => x.ApprovedByUserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача, який затвердив, не може бути пустим.")
            .When(x => x.ApprovedByUserId.HasValue);

        RuleFor(x => x.MetaTitle)
            .MaximumLength(100).WithMessage("Мета-заголовок не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaTitle));

        RuleFor(x => x.MetaDescription)
            .MaximumLength(300).WithMessage("Мета-опис не може перевищувати 300 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaDescription));

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));
    }
}

public class CreateSellerProductRequestValidator : AbstractValidator<CreateSellerProductCommand>
{
    public CreateSellerProductRequestValidator()
    {
        RuleFor(x => x.SellerId)
            .NotEmpty().WithMessage("Ідентифікатор продавця не може бути пустим.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Назва не може бути пустою.")
            .MaximumLength(100).WithMessage("Назва не може перевищувати 100 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithMessage("Невірний формат Slug.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(500).WithMessage("Опис не може перевищувати 500 символів.");

        RuleFor(x => x.PriceCurrency)
            .IsInEnum().WithMessage("Невірна валюта ціни.");

        RuleFor(x => x.PriceAmount)
            .GreaterThan(0).WithMessage("Сума ціни має бути більшою за 0.");

        RuleFor(x => x.Stock)
            .GreaterThan((uint)0).WithMessage("Кількість на складі має бути більше за 0.");

        RuleFor(x => x.Sales)
            .GreaterThanOrEqualTo((uint)0).WithMessage("Кількість продажів не може бути від'ємною.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Ідентифікатор категорії не може бути пустим.");

        RuleFor(x => x.MetaTitle)
            .NotEmpty().WithMessage("Мета-заголовок не може бути пустим.")
            .MaximumLength(100).WithMessage("Мета-заголовок не може перевищувати 100 символів.");

        RuleFor(x => x.MetaDescription)
            .NotEmpty().WithMessage("Мета-опис не може бути пустим.")
            .MaximumLength(300).WithMessage("Мета-опис не може перевищувати 300 символів.");

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));
    }
}

public class UpdateSellerProductRequestValidator : AbstractValidator<UpdateSellerProductCommand>
{
    public UpdateSellerProductRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.");

        RuleFor(x => x.SellerId)
            .NotEmpty().WithMessage("Ідентифікатор продавця не може бути пустим.");

        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("Назва не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithMessage("Невірний формат Slug.")
            .When(x => !string.IsNullOrEmpty(x.Slug));

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Опис не може перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.PriceAmount)
            .GreaterThan(0).WithMessage("Сума ціни має бути більшою за 0.")
            .When(x => x.PriceAmount.HasValue);

        RuleFor(x => x.Stock)
            .GreaterThan((uint)0).WithMessage("Кількість на складі має бути більше за 0.")
            .When(x => x.Stock.HasValue);

        RuleFor(x => x.Sales)
            .GreaterThanOrEqualTo((uint)0).WithMessage("Кількість продажів не може бути від'ємною.")
            .When(x => x.Sales.HasValue);

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Ідентифікатор категорії не може бути пустим.")
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.MetaTitle)
            .MaximumLength(100).WithMessage("Мета-заголовок не може перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaTitle));

        RuleFor(x => x.MetaDescription)
            .MaximumLength(300).WithMessage("Мета-опис не може перевищувати 300 символів.")
            .When(x => !string.IsNullOrEmpty(x.MetaDescription));

        RuleFor(x => x.MetaImage)
            .MustBeValueObject(value => new Url(value))
            .WithName("MetaImage")
            .When(x => !string.IsNullOrEmpty(x.MetaImage));
    }
}

