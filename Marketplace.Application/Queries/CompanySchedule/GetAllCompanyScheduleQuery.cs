using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.CompanySchedule;

public record GetAllCompanyScheduleQuery() : IRequest<List<CompanyScheduleResponse>>;
