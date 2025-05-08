using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Exceptions;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;
    private readonly IEmailService _emailService;

    public RegisterCommandHandler(IUserRepository userRepository, IMapper mapper, IConfiguration configuration, IEmailService emailService, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
        _emailService = emailService;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
            throw new DomainException("Користувач з даною електронною адресою вже існує!");

        var user = _mapper.Map<User>(request);
        user.Password = new Marketplace.Domain.ValueObjects.Password(_passwordHasher.HashPassword(user, request.Password));
        await _userRepository.AddAsync(user, cancellationToken);

        var confirmationLink = $"{_baseUrl}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(user.EmailConfirmationToken)}";
        await _emailService.SendEmailAsync(
        user.Email,
        "Підтвердження електронної пошти",
        $"Будь ласка, підтвердьте вашу пошту, перейшовши за посиланням: <a href='{confirmationLink}'>Підтвердити</a>",
        cancellationToken);

        return _mapper.Map<UserResponse>(user);
    }
}