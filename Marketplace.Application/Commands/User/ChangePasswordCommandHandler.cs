﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Services.Auth;
using MediatR;

namespace Marketplace.Application.Commands.User;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public ChangePasswordCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            return false;

        if (!string.IsNullOrEmpty(user.Password.Value))
        {
            bool passwordVerified = _passwordHasher.VerifyPassword(user.Password.Value, request.CurrentPassword);
            if (!passwordVerified)
                throw new UnauthorizedAccessException("Невірний пароль!");
        }

        // Hash the new password
        string hashedPassword = _passwordHasher.HashPassword(request.NewPassword);
        user.Password = new Password(hashedPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);
        
        return true;
    }
}
