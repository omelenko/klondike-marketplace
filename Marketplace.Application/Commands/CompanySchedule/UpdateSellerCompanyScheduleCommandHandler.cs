﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class UpdateSellerCompanyScheduleCommandHandler : IRequestHandler<UpdateSellerCompanyScheduleCommand, bool>
{
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public UpdateSellerCompanyScheduleCommandHandler(
        ICompanyScheduleRepository companyScheduleRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyScheduleRepository = companyScheduleRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(UpdateSellerCompanyScheduleCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return false;

        // Перевіряємо, чи користувач є власником компанії
        if (!companyUser.IsOwner)
            return false;

        // Отримуємо запис розкладу
        var schedule = await _companyScheduleRepository.GetByIdAsync(request.ScheduleId, cancellationToken);
        if (schedule == null)
            return false;

        // Перевіряємо, чи запис належить компанії користувача
        if (schedule.CompanyId != companyUser.CompanyId)
            return false;

        // Оновлюємо запис розкладу
        schedule.OpenTime = request.OpenTime;
        schedule.CloseTime = request.CloseTime;
        schedule.IsClosed = request.IsClosed;
        schedule.Day = request.Day;

        await _companyScheduleRepository.UpdateAsync(schedule, cancellationToken);
        return true;
    }
}
