using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Marketplace.Application.Commands.Auth;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<Domain.Entities.User> _passwordHasher;
    public ResetPasswordCommandHandler(IUserRepository userRepository, IPasswordHasher<Domain.Entities.User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Користувача не знайдено!");

        if (user.PasswordResetToken != request.Token)
            throw new InvalidOperationException("Неправильний токен оновлення паролю.");

        //user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
        user.Password = new Domain.ValueObjects.Password(_passwordHasher.HashPassword(user, request.NewPassword));
        user.PasswordResetToken = null;
        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}