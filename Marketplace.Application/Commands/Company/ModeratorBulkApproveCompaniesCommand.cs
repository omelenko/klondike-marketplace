﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ModeratorBulkApproveCompaniesCommand(
    List<Guid> CompanyIds,
    Guid ModeratorId
) : IRequest<int>;
