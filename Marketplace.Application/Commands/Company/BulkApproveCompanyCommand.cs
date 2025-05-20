﻿﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record BulkApproveCompanyCommand(List<Guid> Ids) : IRequest<int>;
