using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public class UpdatePasswordCommandHandler : IRequestHandler<UpdatePasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UpdatePasswordCommandHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Користувача не знайдено!");

        //if (!string.IsNullOrEmpty(user.Password.Value))
        //{
        //    var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.CurrentPassword);
        //    if (verificationResult != PasswordVerificationResult.Success)
        //        throw new UnauthorizedAccessException(ErrorMessages.InvalidPassword);
        //}

        //user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
        user.Password = new Password(request.NewPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}