﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class CreateSellerCompanyScheduleCommandHandler : IRequestHandler<CreateSellerCompanyScheduleCommand, Guid>
{
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public CreateSellerCompanyScheduleCommandHandler(
        ICompanyScheduleRepository companyScheduleRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyScheduleRepository = companyScheduleRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<Guid> Handle(CreateSellerCompanyScheduleCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            throw new InvalidOperationException("Користувач не пов'язаний з жодною компанією.");

        // Перевіряємо, чи користувач є власником компанії
        if (!companyUser.IsOwner)
            throw new UnauthorizedAccessException("Тільки власник компанії може створювати розклад.");

        // Перевіряємо, чи вже існує запис для цього дня
        var existingSchedules = await _companyScheduleRepository.GetAllAsync(
            filter: cs => cs.CompanyId == companyUser.CompanyId && cs.Day == request.Day,
            cancellationToken: cancellationToken
        );

        if (existingSchedules.Any())
            throw new InvalidOperationException($"Розклад для дня {request.Day} вже існує.");

        // Створюємо новий запис розкладу
        var schedule = new Domain.Entities.CompanySchedule(
            companyUser.CompanyId,
            request.OpenTime,
            request.CloseTime,
            request.IsClosed,
            request.Day
        );

        await _companyScheduleRepository.AddAsync(schedule, cancellationToken);
        return schedule.Id;
    }
}
