﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class CreateUserSellerRequestCommandHandler : IRequestHandler<CreateUserSellerRequestCommand, Guid>
{
    private readonly ISellerRequestRepository _sellerRequestRepository;
    private readonly IUserRepository _userRepository;

    public CreateUserSellerRequestCommandHandler(
        ISellerRequestRepository sellerRequestRepository,
        IUserRepository userRepository)
    {
        _sellerRequestRepository = sellerRequestRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateUserSellerRequestCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує користувач
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("Користувача не знайдено.");

        // Перевіряємо, чи немає активних заявок від цього користувача
        var existingRequests = await _sellerRequestRepository.GetAllAsync(
            filter: sr => sr.UserId == request.UserId && sr.Status == RequestStatus.Pending,
            cancellationToken: cancellationToken
        );

        if (existingRequests.Any())
            throw new InvalidOperationException("Ви вже маєте активну заявку на створення компанії, яка ще не розглянута.");

        // Створюємо Value Objects
        var companyRequestData = new CompanyRequestData(
            request.CompanyName,
            request.CompanySlug,
            request.CompanyDescription,
            request.CompanyImageUrl,
            request.ContactEmail,
            request.ContactPhone,
            request.AddressRegion,
            request.AddressCity,
            request.AddressStreet,
            request.AddressPostalCode,
            request.MetaTitle,
            request.MetaDescription,
            request.MetaImageUrl
        );

        var financeRequestData = new FinanceRequestData(
            request.BankAccount,
            request.BankName,
            request.BankCode,
            request.TaxId,
            request.PaymentDetails
        );

        var daySchedules = request.DaySchedules.Select(ds =>
            new DayScheduleData(
                Enum.Parse<Day>(ds.Day),
                ds.OpenTime,
                ds.CloseTime,
                ds.IsClosed
            )).ToList();

        var scheduleRequestData = new ScheduleRequestData(daySchedules);

        // Створюємо новий запит
        var sellerRequest = new Domain.Entities.SellerRequest(
            request.UserId,
            companyRequestData,
            financeRequestData,
            scheduleRequestData,
            request.AdditionalInfo
        );

        await _sellerRequestRepository.AddAsync(sellerRequest, cancellationToken);
        return sellerRequest.Id;
    }
}
