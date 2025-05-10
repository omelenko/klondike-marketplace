using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Marketplace.Application.Commands.Auth;

public class UpdatePasswordCommandHandler : IRequestHandler<UpdatePasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<Domain.Entities.User> _passwordHasher;
    private readonly IMapper _mapper;

    public UpdatePasswordCommandHandler(IUserRepository userRepository, IMapper mapper, IPasswordHasher<Domain.Entities.User> passwordHasher)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Користувача не знайдено!");

        if (!string.IsNullOrEmpty(user.Password.Value))
        {
            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password.Value, request.CurrentPassword);
            if (verificationResult != PasswordVerificationResult.Success)
                throw new UnauthorizedAccessException("Невірний пароль!");
        }

        user.Password = new Password(_passwordHasher.HashPassword(user, request.NewPassword));
        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}