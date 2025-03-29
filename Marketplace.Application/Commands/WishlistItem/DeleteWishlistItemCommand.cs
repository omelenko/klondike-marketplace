using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public record DeleteWishlistItemCommand(Guid Id) : IRequest<bool>;
