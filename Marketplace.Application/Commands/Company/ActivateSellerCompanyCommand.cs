﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record ActivateSellerCompanyCommand(Guid UserId) : IRequest<bool>;
