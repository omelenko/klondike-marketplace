﻿using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface ICompanyFinanceRepository : IRepository<CompanyFinance>
{
    Task<CompanyFinance?> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
}
