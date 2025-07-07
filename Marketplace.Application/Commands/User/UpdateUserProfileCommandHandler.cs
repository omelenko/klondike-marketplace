﻿using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Commands.User;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly string _baseUrl;

    public UpdateUserProfileCommandHandler(
        IUserRepository userRepository, 
        ITokenService tokenService, 
        IEmailService emailService, 
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _emailService = emailService;
        _baseUrl = configuration["Frontend:BaseUrl"] 
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<bool> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user == null)
            return false;

        // Оновлення імені користувача
        if (!string.IsNullOrEmpty(request.Username) && request.Username != user.Username)
        {
            user.UpdateUsername(request.Username);
        }

        // Оновлення електронної пошти
        if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email.Value)
        {
            var emailExists = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (emailExists != null && emailExists.Id != user.Id)
                throw new InvalidOperationException("Користувач з даною електронною адресою вже існує!");

            user.Email = new Email(request.Email);
            user.EmailConfirmationToken = _tokenService.GenerateToken();
            user.EmailConfirmed = false;
            user.EmailConfirmedAt = null;

            var confirmationLink = $"{_baseUrl}/confirm-email?id={user.Id}&token={Uri.EscapeDataString(user.EmailConfirmationToken)}";
            await _emailService.SendEmailAsync(
                user.Email,
                "Підтвердження нової електронної пошти",
                $"Будь ласка, підтвердьте вашу нову пошту, перейшовши за посиланням: <a href='{confirmationLink}'>Підтвердити</a>",
                cancellationToken);
        }

        // Оновлення дати народження
        if (request.Birthday.HasValue)
        {
            user.UpdateBirthday(request.Birthday.Value);
        }

        // Оновлення телефону
        if (!string.IsNullOrEmpty(request.Phone))
        {
            var phone = new Phone(request.Phone);
            user.UpdatePhone(phone);
        }
        else if (request.Phone == "")
        {
            // Якщо передано порожній рядок, очищуємо телефон
            user.UpdatePhone(null);
        }

        // Оновлення статі
        if (request.Gender.HasValue)
        {
            user.UpdateGender(request.Gender.Value);
        }

        // Оновлення мови
        if (request.Language.HasValue)
        {
            user.UpdateLanguage(request.Language.Value);
        }

        // Оновлення імені
        if (request.FirstName != null)
        {
            user.UpdateFirstName(request.FirstName);
        }

        // Оновлення прізвища
        if (request.LastName != null)
        {
            user.UpdateLastName(request.LastName);
        }

        // Оновлення аватарки
        if (request.AvatarUrl != null)
        {
            user.UpdateAvatarUrl(request.AvatarUrl);
        }

        await _userRepository.UpdateAsync(user, cancellationToken);
        return true;
    }
}
