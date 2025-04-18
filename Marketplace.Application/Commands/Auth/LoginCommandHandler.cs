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
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user == null || !VerifyPassword(request.Password, user.Password.Value))
            return null;

        var token = await _jwtTokenService.GenerateTokenAsync(user, cancellationToken);

        return new AuthResponse(token, _mapper.Map<UserResponse>(user));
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