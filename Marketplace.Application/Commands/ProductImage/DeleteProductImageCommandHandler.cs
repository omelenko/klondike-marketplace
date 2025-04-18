using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public class DeleteProductImageCommandHandler : IRequestHandler<DeleteProductImageCommand, bool>
{
    private readonly IProductImageRepository _repository;

    public DeleteProductImageCommandHandler(IProductImageRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


