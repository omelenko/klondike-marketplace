using FluentValidation;
using Marketplace.Application.Commands.SellerRequest;

namespace Marketplace.Application.Validators;

public class StoreSellerRequestValidator : AbstractValidator<StoreSellerRequestCommand>
{
    public StoreSellerRequestValidator()
    {
        RuleFor(s => s.AdditionalInfo)
            .MaximumLength(500).WithMessage("Додаткова інформація не має перевищувати 500 символів");
    }
}

public class UpdateSellerRequestValidator : AbstractValidator<UpdateSellerRequestCommand>
{
    public UpdateSellerRequestValidator()
    {
        RuleFor(s => s.AdditionalInfo)
            .MaximumLength(500).WithMessage("Додаткова інформація не має перевищувати 500 символів");
    }
}
