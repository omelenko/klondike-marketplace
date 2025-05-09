using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Extensions;
using Marketplace.Application.Responses;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Repositories;
using MediatR;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMapper _mapper;

    public LoginCommandHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService, IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _mapper = mapper;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Log authentication attempt
            Console.WriteLine($"Login attempt for email: {request.Email}");

            // Try to find user by email or username
            var user = await _userRepository.GetByEmailOrUsernameAsync(request.Email, cancellationToken);

            if (user == null)
            {
                Console.WriteLine($"User not found with email: {request.Email}");
                return null;
            }

            Console.WriteLine($"User found: {user.Username}, Email: {user.Email}");

            bool passwordVerified = VerifyPassword(request.Password, user.Password.Value);
            Console.WriteLine($"Password verification result: {passwordVerified}");

            if (!passwordVerified)
            {
                Console.WriteLine("Password verification failed");
                return null;
            }

            var token = await _jwtTokenService.GenerateTokenAsync(user, cancellationToken);
            Console.WriteLine("Token generated successfully");

            return new AuthResponse(token, _mapper.Map<UserResponse>(user));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during login: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return null;
        }
    }

    private bool VerifyPassword(string password, string password1)
    {
        // Simply compare the passwords directly
        // This allows login with correct credentials regardless of validation rules
        return password == password1;

        // Note: In a production environment, passwords should be hashed
        // and compared using a secure password hashing library
    }
}