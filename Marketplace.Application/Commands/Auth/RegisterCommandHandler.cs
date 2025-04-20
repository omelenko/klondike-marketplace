using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Extensions;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Exceptions;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;
    private readonly IEmailService _emailService;

    public RegisterCommandHandler(IUserRepository userRepository, IMapper mapper, IConfiguration configuration, IEmailService emailService)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
        _emailService = emailService;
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

        var confirmationLink = $"{_baseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(user.EmailConfirmationToken)}";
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