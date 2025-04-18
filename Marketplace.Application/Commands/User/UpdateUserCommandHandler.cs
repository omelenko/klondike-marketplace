using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.User;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public UpdateUserCommandHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"User with ID {command.Id} not found.");

        item.Update(
            username: command.Username ?? command.Username,
            email: command.Email != null ? new Email(command.Email) : null,
            password: command.Password != null ? new Password(command.Password) : null,
            role: command.Role,
            birthday: command.Birthday,
            lastSeenAt: command.LastSeenAt,
            emailConfirmationToken: command.EmailConfirmationToken,
            passwordResetToken: command.PasswordResetToken,
            emailConfirmedAt: command.EmailConfirmedAt
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

