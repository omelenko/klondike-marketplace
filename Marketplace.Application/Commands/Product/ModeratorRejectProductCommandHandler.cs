﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class ModeratorRejectProductCommandHandler : IRequestHandler<ModeratorRejectProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public ModeratorRejectProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorRejectProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _repository.GetByIdAsync(request.ProductId, cancellationToken);
            if (product == null)
                return false;

            await _repository.RejectAsync(request.ProductId, request.Reason, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
