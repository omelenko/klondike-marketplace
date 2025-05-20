﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ModeratorRejectCompanyCommand(
    Guid CompanyId
) : IRequest<bool>;
