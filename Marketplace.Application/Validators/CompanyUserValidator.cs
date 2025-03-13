using FluentValidation;
using Marketplace.Application.Requests;

namespace Marketplace.Application.Validators;

public class StoreCompanyUserRequestValidator : AbstractValidator<StoreCompanyUserRequest>
{
    public StoreCompanyUserRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Ідентифікатор компанії не може бути пустим.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");
    }
}

public class UpdateCompanyUserRequestValidator : AbstractValidator<UpdateCompanyUserRequest>
{
    public UpdateCompanyUserRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Ідентифікатор компанії не може бути пустим.")
            .When(x => x.CompanyId.HasValue);

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.")
            .When(x => x.UserId.HasValue);
    }
}
