﻿﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record BulkRejectCompanyCommand(List<Guid> Ids) : IRequest<int>;
