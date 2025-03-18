using FluentValidation;
using Marketplace.Application.Commands.WishlistItem;

namespace Marketplace.Application.Validators;

public class StoreWishlistRequestValidator : AbstractValidator<StoreWishlistCommand>
{
    public StoreWishlistRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Назва не може бути пустою.")
            .MaximumLength(255).WithMessage("Назва не може перевищувати 255 символів.");
    }
}

public class UpdateWishlistRequestValidator : AbstractValidator<UpdateWishlistCommand>
{
    public UpdateWishlistRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(255).WithMessage("Назва не може перевищувати 255 символів.")
            .When(x => !string.IsNullOrEmpty(x.Name));
    }
}

