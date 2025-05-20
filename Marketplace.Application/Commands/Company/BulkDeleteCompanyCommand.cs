﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record BulkDeleteCompanyCommand(List<Guid> Ids) : IRequest<int>;
