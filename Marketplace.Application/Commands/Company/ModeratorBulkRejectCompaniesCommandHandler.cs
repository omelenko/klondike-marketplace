﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ModeratorBulkRejectCompaniesCommandHandler : IRequestHandler<ModeratorBulkRejectCompaniesCommand, int>
{
    private readonly ICompanyRepository _repository;

    public ModeratorBulkRejectCompaniesCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkRejectCompaniesCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            await _repository.BulkRejectAsync(request.CompanyIds, cancellationToken);
            rejectedCount = request.CompanyIds.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно відхилених компаній
        }

        return rejectedCount;
    }
}
