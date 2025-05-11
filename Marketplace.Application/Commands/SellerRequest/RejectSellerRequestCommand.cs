using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record RejectSellerRequestCommand(Guid Id, Guid UserId) : IRequest<Unit>;
