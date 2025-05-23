﻿﻿using MediatR;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Commands.User;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, bool>
{
    private readonly IUserRepository _repository;

    public UpdateUserRoleCommandHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            return false;

        // Try to parse the role string to the Role enum
        if (!Enum.TryParse<Role>(request.Role, true, out var roleEnum))
            return false;

        // Update the user's role
        user.UpdateRole(roleEnum);
        await _repository.UpdateAsync(user, cancellationToken);

        return true;
    }
}
