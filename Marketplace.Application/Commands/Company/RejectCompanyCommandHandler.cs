﻿﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class RejectCompanyCommandHandler : IRequestHandler<RejectCompanyCommand, bool>
{
    private readonly ICompanyRepository _repository;

    public RejectCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(RejectCompanyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var company = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (company == null)
                return false;

            await _repository.RejectAsync(request.Id, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
