﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ModeratorBulkRejectCompaniesCommand(
    List<Guid> CompanyIds
) : IRequest<int>;
