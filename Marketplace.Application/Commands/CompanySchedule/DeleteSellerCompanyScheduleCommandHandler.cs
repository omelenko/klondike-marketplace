﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class DeleteSellerCompanyScheduleCommandHandler : IRequestHandler<DeleteSellerCompanyScheduleCommand, bool>
{
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public DeleteSellerCompanyScheduleCommandHandler(
        ICompanyScheduleRepository companyScheduleRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyScheduleRepository = companyScheduleRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(DeleteSellerCompanyScheduleCommand request, CancellationToken cancellationToken)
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

        // Видаляємо запис розкладу
        await _companyScheduleRepository.DeleteAsync(schedule.Id, cancellationToken);
        return true;
    }
}
