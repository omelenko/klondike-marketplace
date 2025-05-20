﻿using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public record UpdateSellerCompanyUserCommand(
    Guid OwnerUserId,
    Guid UserIdToUpdate,
    bool IsOwner
) : IRequest<bool>;
