﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ModeratorRejectCompanyCommandHandler : IRequestHandler<ModeratorRejectCompanyCommand, bool>
{
    private readonly ICompanyRepository _repository;

    public ModeratorRejectCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorRejectCompanyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var company = await _repository.GetByIdAsync(request.CompanyId, cancellationToken);
            if (company == null)
                return false;

            await _repository.RejectAsync(request.CompanyId, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
