﻿using FluentValidation;
using Marketplace.Application.Commands.Address;

namespace Marketplace.Application.Validators.Address;

public class BulkDeleteAddressCommandValidator : AbstractValidator<BulkDeleteAddressCommand>
{
    public BulkDeleteAddressCommandValidator()
    {
        RuleFor(x => x.Ids)
            .NotEmpty().WithMessage("Список ID адрес не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID адрес повинен містити хоча б один елемент");
            
        RuleForEach(x => x.Ids)
            .NotEmpty().WithMessage("ID адреси не може бути порожнім");
    }
}
