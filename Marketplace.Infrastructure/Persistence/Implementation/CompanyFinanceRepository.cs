﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class CompanyFinanceRepository : Repository<CompanyFinance>, ICompanyFinanceRepository
{
    private readonly DbSet<CompanyFinance> _dbSet;

    public CompanyFinanceRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<CompanyFinance>();
    }

    public async Task<CompanyFinance?> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(cf => cf.CompanyId == companyId, cancellationToken);
    }
}
