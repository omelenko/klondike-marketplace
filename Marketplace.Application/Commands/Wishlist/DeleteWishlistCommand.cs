using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public record DeleteWishlistCommand(Guid Id) : IRequest<bool>;
