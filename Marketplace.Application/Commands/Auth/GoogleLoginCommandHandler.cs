using AutoMapper;
using Google.Apis.Auth;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Configuration;

public class GoogleLoginCommandHandler : IRequestHandler<GoogleLoginCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly string _googleClientId;
    private readonly IMapper _mapper;

    public GoogleLoginCommandHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService, IConfiguration configuration, IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _googleClientId = configuration["Authentication:Google:ClientId"]
            ?? throw new ArgumentNullException("Authentication:Google:ClientId is not configured.");
        _mapper = mapper;
    }

    public async Task<AuthResponse> Handle(GoogleLoginCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"GoogleLoginCommandHandler: Received Google login request");
        Console.WriteLine($"GoogleLoginCommandHandler: Client ID configured: {_googleClientId}");
        Console.WriteLine($"GoogleLoginCommandHandler: Token length: {request.idToken?.Length ?? 0}");

        var payload = await GoogleJsonWebSignature.ValidateAsync(request.idToken, new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new[] { _googleClientId }
        });

        Console.WriteLine($"GoogleLoginCommandHandler: Token validated successfully for email: {payload.Email}");

        var user = await _userRepository.GetByEmailAsync(payload.Email, cancellationToken);

        if (user == null)
        {
            Console.WriteLine($"GoogleLoginCommandHandler: Creating new user for email: {payload.Email}");

            // Generate a safe username from email if name is not available
            var username = !string.IsNullOrEmpty(payload.Name)
                ? payload.Name
                : payload.Email.Split('@')[0];

            // Clean username - remove invalid characters and limit length
            username = System.Text.RegularExpressions.Regex.Replace(username, @"[^a-zA-Z0-9_]", "");
            if (username.Length > 90) // Leave space for timestamp suffix
            {
                username = username[..90];
            }
            if (string.IsNullOrEmpty(username))
            {
                username = "GoogleUser";
            }

            // Ensure username is unique by adding timestamp if needed
            var existingUserWithUsername = await _userRepository.GetByUsernameAsync(username, cancellationToken);
            if (existingUserWithUsername != null)
            {
                username = $"{username}_{DateTime.UtcNow.Ticks}";
            }

            Console.WriteLine($"GoogleLoginCommandHandler: Using username: {username}");

            user = new User
            {
                Id = Guid.NewGuid(),
                Email = new Email(payload.Email),
                Username = username,
                Password = new Password("GoogleAuth_" + Guid.NewGuid().ToString("N")[..16] + "!A1"), // Generate secure dummy password for Google users
                Role = Role.Buyer,
                EmailConfirmedAt = DateTime.UtcNow,
                EmailConfirmed = true,
                LastSeenAt = DateTime.UtcNow,
                IsApproved = true // Google users are auto-approved
            };

            try
            {
                await _userRepository.AddAsync(user, cancellationToken);
                Console.WriteLine($"GoogleLoginCommandHandler: User created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GoogleLoginCommandHandler: Error creating user: {ex.Message}");
                throw;
            }
        }
        else
        {
            Console.WriteLine($"GoogleLoginCommandHandler: Existing user found for email: {payload.Email}");
        }

        user.LastSeenAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, cancellationToken);

        var token = await _jwtTokenService.GenerateTokenAsync(user, cancellationToken);
        return new AuthResponse(token, _mapper.Map<UserResponse>(user));
    }
}