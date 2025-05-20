﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record DeactivateSellerCompanyCommand(Guid UserId) : IRequest<bool>;
