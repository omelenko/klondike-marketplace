﻿﻿using MediatR;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Services.Auth;

namespace Marketplace.Application.Commands.User;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IUserRepository repository, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Check if user with this email already exists
        var existingUser = await _repository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Користувач з такою електронною поштою вже існує");
        }

        // Hash the password
        var hashedPassword = _passwordHasher.HashPassword(request.Password);

        // Create email and password value objects
        var email = new Email(request.Email);
        var password = new Password(hashedPassword);

        // Create phone value object if provided
        Phone? phone = null;
        if (!string.IsNullOrEmpty(request.Phone))
        {
            phone = new Phone(request.Phone);
        }

        // Create user entity
        var user = new Domain.Entities.User(
            request.Username,
            email,
            password,
            request.Role,
            phone,
            request.Gender,
            request.Language,
            request.FirstName,
            request.LastName);

        // Set birthday if provided
        if (request.Birthday.HasValue)
        {
            user.UpdateBirthday(request.Birthday.Value);
        }

        // Auto-approve user when created through admin panel
        user.ConfirmEmail(); // Automatically confirm email
        if (request.CreatedByUserId.HasValue)
        {
            user.Approve(request.CreatedByUserId.Value); // Automatically approve user
        }

        // Save user to database
        await _repository.AddAsync(user, cancellationToken);

        return user.Id;
    }
}
