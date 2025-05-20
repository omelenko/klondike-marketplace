﻿﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ApproveCompanyCommand(Guid Id) : IRequest<bool>;
