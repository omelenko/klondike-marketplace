using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record UpdateSellerRequestCommand(
    Guid Id,
    RequestStatus Status,
    string AdditionalInfo
    ) : IRequest<Unit>;
