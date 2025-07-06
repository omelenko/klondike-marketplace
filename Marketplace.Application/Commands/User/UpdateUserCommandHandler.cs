using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Services.Auth;
using MediatR;

namespace Marketplace.Application.Commands.User;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public UpdateUserCommandHandler(IUserRepository repository, IMapper mapper, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<Unit> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"User with ID {command.Id} not found.");

        // Hash password if provided
        Password? hashedPassword = null;
        if (!string.IsNullOrEmpty(command.Password))
        {
            var hashedPasswordString = _passwordHasher.HashPassword(command.Password);
            hashedPassword = new Password(hashedPasswordString);
        }

        // Create phone value object if provided
        Phone? phone = null;
        if (!string.IsNullOrEmpty(command.Phone))
        {
            phone = new Phone(command.Phone);
        }

        item.Update(
            username: command.Username,
            email: command.Email != null ? new Email(command.Email) : null,
            password: hashedPassword,
            role: command.Role,
            birthday: command.Birthday,
            phone: phone,
            gender: command.Gender,
            language: command.Language,
            firstName: command.FirstName,
            lastName: command.LastName,
            avatarUrl: command.AvatarUrl,
            lastSeenAt: command.LastSeenAt,
            emailConfirmationToken: command.EmailConfirmationToken,
            passwordResetToken: command.PasswordResetToken,
            emailConfirmedAt: command.EmailConfirmedAt
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

