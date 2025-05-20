﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ModeratorApproveCompanyCommandHandler : IRequestHandler<ModeratorApproveCompanyCommand, bool>
{
    private readonly ICompanyRepository _repository;

    public ModeratorApproveCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorApproveCompanyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var company = await _repository.GetByIdAsync(request.CompanyId, cancellationToken);
            if (company == null)
                return false;

            await _repository.ApproveAsync(request.CompanyId, request.ModeratorId, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
