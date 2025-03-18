using FluentValidation;
using Marketplace.Application.Commands.Review;

namespace Marketplace.Application.Validators;

public class StoreReviewRequestValidator : AbstractValidator<StoreReviewCommand>
{
    public StoreReviewRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.");

        RuleFor(x => x.RatingId)
            .NotEmpty().WithMessage("Ідентифікатор рейтингу не може бути пустим.");

        RuleFor(x => x.ParentId)
            .NotEmpty().WithMessage("Ідентифікатор батьківського відгуку не може бути пустим.");

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Коментар не може бути пустим.")
            .MaximumLength(1000).WithMessage("Коментар не може перевищувати 1000 символів.");
    }
}

public class UpdateReviewRequestValidator : AbstractValidator<UpdateReviewCommand>
{
    public UpdateReviewRequestValidator()
    {
        RuleFor(x => x.RatingId)
            .NotEmpty().WithMessage("Ідентифікатор рейтингу не може бути пустим.")
            .When(x => x.RatingId.HasValue);

        RuleFor(x => x.Comment)
            .MaximumLength(1000).WithMessage("Коментар не може перевищувати 1000 символів.")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

