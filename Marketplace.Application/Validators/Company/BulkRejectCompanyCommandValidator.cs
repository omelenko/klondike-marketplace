﻿﻿using FluentValidation;
using Marketplace.Application.Commands.Company;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.Company;

public class BulkRejectCompanyCommandValidator : AbstractValidator<BulkRejectCompanyCommand>
{
    public BulkRejectCompanyCommandValidator()
    {
        RuleFor(x => x.Ids)
            .NotEmpty().WithMessage("Список ID компаній не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID компаній повинен містити хоча б один елемент");
            
        RuleForEach(x => x.Ids)
            .NotEmpty().WithMessage("ID компанії не може бути порожнім");
    }
}
