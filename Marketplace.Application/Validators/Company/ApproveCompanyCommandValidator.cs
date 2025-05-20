﻿﻿using FluentValidation;
using Marketplace.Application.Commands.Company;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.Company;

public class ApproveCompanyCommandValidator : AbstractValidator<ApproveCompanyCommand>
{
    private readonly ICompanyRepository _repository;

    public ApproveCompanyCommandValidator(ICompanyRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID компанії не може бути порожнім")
            .MustAsync(ExistAsync).WithMessage("Компанія з вказаним ID не існує");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
