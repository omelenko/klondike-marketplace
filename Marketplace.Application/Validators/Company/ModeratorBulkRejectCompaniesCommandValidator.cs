﻿using FluentValidation;
using Marketplace.Application.Commands.Company;

namespace Marketplace.Application.Validators.Company;

public class ModeratorBulkRejectCompaniesCommandValidator : AbstractValidator<ModeratorBulkRejectCompaniesCommand>
{
    public ModeratorBulkRejectCompaniesCommandValidator()
    {
        RuleFor(x => x.CompanyIds)
            .NotEmpty().WithMessage("Список ID компаній не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID компаній повинен містити хоча б один елемент");
            
        RuleForEach(x => x.CompanyIds)
            .NotEmpty().WithMessage("ID компанії не може бути порожнім");
    }
}
