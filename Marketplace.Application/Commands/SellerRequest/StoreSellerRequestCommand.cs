using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record StoreSellerRequestCommand(
    Guid UserId,
    CompanyRequestData CompanyRequestData,
    FinanceRequestData FinanceRequestData,
    ScheduleRequestData ScheduleRequestData,
    RequestStatus Status,
    string AdditionalInfo
    ) : IRequest<Guid>;
