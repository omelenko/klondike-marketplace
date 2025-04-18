using AutoMapper;
using Marketplace.Application.Configs;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly FrontendConfig _config;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public ResetPasswordCommandHandler(IUserRepository userRepository, FrontendConfig frontendConfig, IMapper mapper, IEmailService emailService, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _config = frontendConfig;
        _emailService = emailService;
        _tokenService = tokenService;
        _mapper = mapper;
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