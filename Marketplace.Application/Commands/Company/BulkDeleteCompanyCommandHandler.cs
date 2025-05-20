﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class BulkDeleteCompanyCommandHandler : IRequestHandler<BulkDeleteCompanyCommand, int>
{
    private readonly ICompanyRepository _repository;

    public BulkDeleteCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(BulkDeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        int deletedCount = 0;

        foreach (var id in request.Ids)
        {
            var item = await _repository.GetByIdAsync(id, cancellationToken);
            if (item != null)
            {
                await _repository.DeleteAsync(item.Id, cancellationToken);
                deletedCount++;
            }
        }

        return deletedCount;
    }
}
