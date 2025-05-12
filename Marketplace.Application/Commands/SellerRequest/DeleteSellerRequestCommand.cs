using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record DeleteSellerRequestCommand(Guid Id) : IRequest<Unit>;
