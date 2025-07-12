using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record MoveSellerRequestFilesToCompanyCommand(
    Guid SellerRequestId,
    Guid CompanyId
) : IRequest<bool>;
