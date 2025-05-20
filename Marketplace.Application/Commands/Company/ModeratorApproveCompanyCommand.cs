﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ModeratorApproveCompanyCommand(
    Guid CompanyId,
    Guid ModeratorId
) : IRequest<bool>;
