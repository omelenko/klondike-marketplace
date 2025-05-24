﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class ModeratorApproveProductCommandHandler : IRequestHandler<ModeratorApproveProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public ModeratorApproveProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorApproveProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _repository.GetByIdAsync(request.ProductId, cancellationToken);
            if (product == null)
                return false;

            await _repository.ApproveAsync(request.ProductId, request.ModeratorId, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
