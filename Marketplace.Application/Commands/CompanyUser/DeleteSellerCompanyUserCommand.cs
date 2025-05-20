﻿using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public record DeleteSellerCompanyUserCommand(
    Guid OwnerUserId,
    Guid UserIdToDelete
) : IRequest<bool>;
