﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanySchedule;

public record GetSellerCompanyScheduleQuery(Guid UserId) : IRequest<List<CompanyScheduleResponse>>;
