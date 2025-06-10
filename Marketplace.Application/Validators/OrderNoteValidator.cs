using FluentValidation;
using Marketplace.Application.Commands.Order;

namespace Marketplace.Application.Validators;

public class AddOrderNoteCommandValidator : AbstractValidator<AddOrderNoteCommand>
{
    public AddOrderNoteCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("Order ID is required.");

        RuleFor(x => x.Note)
            .NotEmpty()
            .WithMessage("Note content is required.")
            .MaximumLength(1000)
            .WithMessage("Note content cannot exceed 1000 characters.");
    }
}
