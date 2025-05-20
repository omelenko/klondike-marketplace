﻿using MediatR;

namespace Marketplace.Application.Commands.User;

public record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword
) : IRequest<bool>;
