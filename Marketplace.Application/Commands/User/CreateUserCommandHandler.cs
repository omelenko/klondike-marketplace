﻿﻿using MediatR;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Commands.User;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _repository;

    public CreateUserCommandHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Create email and password value objects
        var email = new Email(request.Email);
        var password = new Password(request.Password);

        // Create user entity
        var user = new Domain.Entities.User(
            request.Username,
            email,
            password,
            request.Role);

        // Save user to database
        await _repository.AddAsync(user, cancellationToken);

        return user.Id;
    }
}
