﻿using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public record DeleteSellerCompanyScheduleCommand(
    Guid UserId,
    Guid ScheduleId
) : IRequest<bool>;
