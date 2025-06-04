using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record UpdateSellerRequestCommand(
    Guid Id,
    RequestStatus Status,
    string AdditionalInfo,
    CompanyRequestData? CompanyRequestData = null,
    FinanceRequestData? FinanceRequestData = null,
    ScheduleRequestData? ScheduleRequestData = null
    ) : IRequest<Unit>;
