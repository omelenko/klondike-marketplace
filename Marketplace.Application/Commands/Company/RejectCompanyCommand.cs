﻿﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record RejectCompanyCommand(Guid Id) : IRequest<bool>;
