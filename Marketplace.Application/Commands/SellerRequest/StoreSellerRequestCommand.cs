using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record StoreSellerRequestCommand(
    Guid UserId,
    Guid CompanyId,
    RequestStatus Status,
    string AdditionalInfo
    ) : IRequest<Guid>;
