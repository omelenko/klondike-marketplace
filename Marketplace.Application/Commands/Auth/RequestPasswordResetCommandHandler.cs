using AutoMapper;
using Marketplace.Application.Configs;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly FrontendConfig _config;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public RequestPasswordResetCommandHandler(IUserRepository userRepository, FrontendConfig frontendConfig, IMapper mapper, IEmailService emailService, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _config = frontendConfig;
        _emailService = emailService;
        _tokenService = tokenService;
        _mapper = mapper;
    }

    public async Task Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
            return;

        user.PasswordResetToken = _tokenService.GenerateToken();
        await _userRepository.UpdateAsync(user, cancellationToken);

        var resetLink = $"{_config.BaseUrl}/reset-password?userId={user.Id}&token={Uri.EscapeDataString(user.PasswordResetToken)}";
        await _emailService.SendEmailAsync(
            user.Email,
            "Скидання пароля",
            $"Скиньте пароль, перейшовши за посиланням: <a href='{resetLink}'>Скинути пароль</a>",
            cancellationToken);
    }
}