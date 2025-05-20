using MediatR;

namespace Marketplace.Application.Commands.Product;

public record DeleteProductCommand(Guid Id) : IRequest<bool>
{
    public Guid? SellerId { get; init; }

    public DeleteProductCommand(Guid id, Guid sellerId) : this(id)
    {
        SellerId = sellerId;
    }
};
