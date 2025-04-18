using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Configs;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;
    private readonly FrontendConfig _config;
    private readonly IEmailService _emailService;

    public UpdateProfileCommandHandler(IUserRepository userRepository, ITokenService tokenService, IMapper mapper, FrontendConfig config)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _mapper = mapper;
        _config = config;
    }

    public async Task<UserResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Користувача не знайдено!");

        if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
        {
            var emailExists = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (emailExists != null)
                throw new InvalidOperationException("Користувач з даною електронною адресою вже існує!");

            user.Email = new Email(request.Email);
            user.EmailConfirmationToken = _tokenService.GenerateToken();
            user.EmailConfirmedAt = null;

            var confirmationLink = $"{_config.BaseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(user.EmailConfirmationToken)}";
            await _emailService.SendEmailAsync(
            user.Email,
            "Підтвердження нової електронної пошти",
            $"Будь ласка, підтвердьте вашу нову пошту, перейшовши за посиланням: <a href='{confirmationLink}'>Підтвердити</a>",
            cancellationToken);
        }

        //_mapper.Map(dto, user);
        await _userRepository.UpdateAsync(user, cancellationToken);

        return _mapper.Map<UserResponse>(user);
    }
}