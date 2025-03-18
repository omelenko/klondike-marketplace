using FluentValidation;
using Marketplace.Application.Commands.CompanySchedule;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Validators;

public class StoreCompanyScheduleRequestValidator : AbstractValidator<StoreCompanyScheduleCommand>
{
    public StoreCompanyScheduleRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Ідентифікатор компанії не може бути порожнім.");

        RuleFor(x => x.OpenTime)
            .LessThan(x => x.CloseTime).WithMessage("Час відкриття повинен бути меншим за час закриття.")
            .When(x => !x.IsClosed);

        RuleFor(x => x.CloseTime)
            .GreaterThan(x => x.OpenTime).WithMessage("Час закриття повинен бути більшим за час відкриття.")
            .When(x => !x.IsClosed);

        RuleFor(x => x.Day)
            .IsInEnum().WithMessage("Неправильний день тижня.");
    }
}

public class UpdateCompanyScheduleRequestValidator : AbstractValidator<UpdateCompanyScheduleCommand>
{
    public UpdateCompanyScheduleRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Ідентифікатор компанії не може бути порожнім.")
            .When(x => x.CompanyId.HasValue);

        RuleFor(x => x.OpenTime)
            .LessThan(x => x.CloseTime).WithMessage("Час відкриття повинен бути меншим за час закриття.")
            .When(x => x.OpenTime.HasValue && x.CloseTime.HasValue && !(x.IsClosed ?? false));

        RuleFor(x => x.CloseTime)
            .GreaterThan(x => x.OpenTime).WithMessage("Час закриття повинен бути більшим за час відкриття.")
            .When(x => x.OpenTime.HasValue && x.CloseTime.HasValue && !(x.IsClosed ?? false));

        RuleFor(x => x.Day)
            .IsInEnum().WithMessage("Неправильний день тижня.")
            .When(x => x.Day.HasValue);
    }
}

