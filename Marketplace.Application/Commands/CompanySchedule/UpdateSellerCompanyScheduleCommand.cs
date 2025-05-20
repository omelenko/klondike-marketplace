﻿using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public record UpdateSellerCompanyScheduleCommand(
    Guid UserId,
    Guid ScheduleId,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed,
    Day Day
) : IRequest<bool>;
