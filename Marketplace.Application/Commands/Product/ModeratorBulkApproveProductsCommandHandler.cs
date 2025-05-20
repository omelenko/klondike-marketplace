﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class ModeratorBulkApproveProductsCommandHandler : IRequestHandler<ModeratorBulkApproveProductsCommand, int>
{
    private readonly IProductRepository _repository;

    public ModeratorBulkApproveProductsCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkApproveProductsCommand request, CancellationToken cancellationToken)
    {
        int approvedCount = 0;

        try
        {
            await _repository.BulkApproveAsync(request.ProductIds, request.ModeratorId, cancellationToken);
            approvedCount = request.ProductIds.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно схвалених продуктів
        }

        return approvedCount;
    }
}
