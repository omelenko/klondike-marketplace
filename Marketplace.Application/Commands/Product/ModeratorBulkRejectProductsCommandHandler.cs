﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class ModeratorBulkRejectProductsCommandHandler : IRequestHandler<ModeratorBulkRejectProductsCommand, int>
{
    private readonly IProductRepository _repository;

    public ModeratorBulkRejectProductsCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkRejectProductsCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            await _repository.BulkRejectAsync(request.ProductIds, request.Reason, cancellationToken);
            rejectedCount = request.ProductIds.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно відхилених продуктів
        }

        return rejectedCount;
    }
}
