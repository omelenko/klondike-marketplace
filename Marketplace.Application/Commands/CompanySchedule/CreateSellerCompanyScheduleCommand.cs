﻿using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public record CreateSellerCompanyScheduleCommand(
    Guid UserId,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed,
    Day Day
) : IRequest<Guid>;
