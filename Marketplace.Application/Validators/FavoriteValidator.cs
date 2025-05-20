using FluentValidation;
using Marketplace.Application.Commands.Favorite;

namespace Marketplace.Application.Validators;

public class StoreFavoriteRequestValidator : AbstractValidator<StoreFavoriteCommand>
{
    public StoreFavoriteRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор товару не може бути пустим.");
    }
}

public class UpdateFavoriteRequestValidator : AbstractValidator<UpdateFavoriteCommand>
{
    public UpdateFavoriteRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ідентифікатор улюбленого товару не може бути пустим.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.")
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор товару не може бути пустим.")
            .When(x => x.ProductId.HasValue);
    }
}
