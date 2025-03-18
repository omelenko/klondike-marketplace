using FluentValidation;
using Marketplace.Application.Commands.Rating;

namespace Marketplace.Application.Validators;

public class StoreRatingRequestValidator : AbstractValidator<StoreRatingCommand>
{
    public StoreRatingRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор продукту не може бути пустим.");

        RuleFor(x => x.Service)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за сервіс має бути від 1 до 5.");

        RuleFor(x => x.DeliveryTime)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за час доставки має бути від 1 до 5.");

        RuleFor(x => x.Accuracy)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за точність має бути від 1 до 5.");

        RuleFor(x => x.Comment)
            .MaximumLength(500).WithMessage("Коментар не може перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

public class UpdateRatingRequestValidator : AbstractValidator<UpdateRatingCommand>
{
    public UpdateRatingRequestValidator()
    {
        RuleFor(x => x.Service)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за сервіс має бути від 1 до 5.")
            .When(x => x.Service.HasValue);

        RuleFor(x => x.DeliveryTime)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за час доставки має бути від 1 до 5.")
            .When(x => x.DeliveryTime.HasValue);

        RuleFor(x => x.Accuracy)
            .InclusiveBetween(1, 5).WithMessage("Оцінка за точність має бути від 1 до 5.")
            .When(x => x.Accuracy.HasValue);

        RuleFor(x => x.Comment)
            .MaximumLength(500).WithMessage("Коментар не може перевищувати 500 символів.")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

