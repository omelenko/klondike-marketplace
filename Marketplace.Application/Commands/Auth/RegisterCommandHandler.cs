using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Configs;
using Marketplace.Application.Extensions;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Exceptions;
using Marketplace.Domain.Repositories;
using MediatR;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly FrontendConfig _config;
    private readonly IEmailService _emailService;

    public RegisterCommandHandler(IUserRepository userRepository, IMapper mapper, FrontendConfig config)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _config = config;
    }

    public async Task<UserResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
            throw new DomainException("Користувач з даною електронною адресою вже існує!");

        var user = _mapper.Map<User>(request);
        await _userRepository.AddAsync(user, cancellationToken);
        if (user == null || !VerifyPassword(request.Password, user.Password.Value))
            return null;

        var confirmationLink = $"{_config.BaseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(user.EmailConfirmationToken)}";
        await _emailService.SendEmailAsync(
        user.Email,
        "Підтвердження електронної пошти",
        $"Будь ласка, підтвердьте вашу пошту, перейшовши за посиланням: <a href='{confirmationLink}'>Підтвердити</a>",
        cancellationToken);

        return _mapper.Map<UserResponse>(user);
    }

    private bool VerifyPassword(string password, string password1)
    {
        if (ValidationExtensions.IsValidPassword(password) == ValidationExtensions.IsValidPassword(password1))
        {
            return password == password1;
        }
        else
        {
            return false;
        }
    }
}