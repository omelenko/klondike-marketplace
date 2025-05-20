﻿using FluentValidation;
using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.SellerRequest;

public class ModeratorApproveSellerRequestCommandValidator : AbstractValidator<ModeratorApproveSellerRequestCommand>
{
    private readonly ISellerRequestRepository _repository;

    public ModeratorApproveSellerRequestCommandValidator(ISellerRequestRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.RequestId)
            .NotEmpty().WithMessage("ID запиту не може бути порожнім")
            .MustAsync(ExistAsync).WithMessage("Запит з вказаним ID не існує");

        RuleFor(x => x.ModeratorId)
            .NotEmpty().WithMessage("ID модератора не може бути порожнім");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
