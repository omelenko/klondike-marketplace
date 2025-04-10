using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

public class LoginCommandHandler : IRequestHandler<LoginCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public LoginCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);
        if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            return null;

        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            Password = user.Password.Value,
            Birthday = user.Birthday!.Value,
            Role = user.Role,
            ApprovedAt = user.ApprovedAt!.Value,
            IsApproved = user.IsApproved,
            ApprovedByUserId = user.ApprovedByUserId!.Value
        };
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        // Реалізуйте перевірку пароля (наприклад, BCrypt)
        return password == passwordHash; // Тимчасово проста перевірка
    }
}