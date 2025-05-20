﻿﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class BulkRejectCompanyCommandHandler : IRequestHandler<BulkRejectCompanyCommand, int>
{
    private readonly ICompanyRepository _repository;

    public BulkRejectCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(BulkRejectCompanyCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            await _repository.BulkRejectAsync(request.Ids, cancellationToken);
            rejectedCount = request.Ids.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно відхилених компаній
        }

        return rejectedCount;
    }
}
