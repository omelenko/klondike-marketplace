using FluentValidation;
using Marketplace.Application.Commands.WishlistItem;

namespace Marketplace.Application.Validators;

public class StoreWishlistItemRequestValidator : AbstractValidator<StoreWishlistItemCommand>
{
    public StoreWishlistItemRequestValidator()
    {
        RuleFor(x => x.WishlistId)
            .NotEmpty().WithMessage("Ідентифікатор списку бажаного не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.");
    }
}

public class UpdateWishlistItemRequestValidator : AbstractValidator<UpdateWishlistItemCommand>
{
    public UpdateWishlistItemRequestValidator()
    {
        RuleFor(x => x.WishlistId)
            .NotEmpty().WithMessage("Ідентифікатор списку бажаного не може бути пустим.")
            .When(x => x.WishlistId.HasValue);

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.")
            .When(x => x.ProductId.HasValue);
    }
}

