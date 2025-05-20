﻿using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public record AddSellerCompanyUserCommand(
    Guid OwnerUserId,
    Guid UserIdToAdd,
    bool IsOwner
) : IRequest<Guid>;
