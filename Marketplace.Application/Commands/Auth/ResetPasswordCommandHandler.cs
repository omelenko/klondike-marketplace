using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    public ResetPasswordCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Користувача не знайдено!");

        if (user.PasswordResetToken != request.Token)
            throw new InvalidOperationException("Неправильний токен оновлення паролю.");

        //user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
        user.Password = new Domain.ValueObjects.Password(request.NewPassword);
        user.PasswordResetToken = null;
        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}