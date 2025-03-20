using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public record UpdateWishlistCommand(
    Guid Id,
    string? Name
) : IRequest<Unit>;