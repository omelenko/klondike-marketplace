using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public record UpdateWishlistCommand(
    Guid Id,
    string? Name
) : IRequest<Unit>;