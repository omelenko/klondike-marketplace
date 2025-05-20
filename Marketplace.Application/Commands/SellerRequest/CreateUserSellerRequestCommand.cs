﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record CreateUserSellerRequestCommand(
    Guid UserId,
    Guid CompanyId,
    string AdditionalInfo
) : IRequest<Guid>;
