using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public record DeleteCompanyScheduleCommand(Guid Id) : IRequest<bool>;
