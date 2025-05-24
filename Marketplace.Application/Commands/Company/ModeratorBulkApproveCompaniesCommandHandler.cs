﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ModeratorBulkApproveCompaniesCommandHandler : IRequestHandler<ModeratorBulkApproveCompaniesCommand, int>
{
    private readonly ICompanyRepository _repository;

    public ModeratorBulkApproveCompaniesCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkApproveCompaniesCommand request, CancellationToken cancellationToken)
    {
        int approvedCount = 0;

        try
        {
            await _repository.BulkApproveAsync(request.CompanyIds, request.ModeratorId, cancellationToken);
            approvedCount = request.CompanyIds.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно схвалених компаній
        }

        return approvedCount;
    }
}
