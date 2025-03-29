using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanySchedule;

public record GetCompanyScheduleQuery(Guid Id) : IRequest<CompanyScheduleResponse>;
