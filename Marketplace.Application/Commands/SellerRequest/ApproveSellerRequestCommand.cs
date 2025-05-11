using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record ApproveSellerRequestCommand(Guid Id, Guid UserId) : IRequest<Unit>;
