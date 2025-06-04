﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record CreateUserSellerRequestCommand(
    Guid UserId,
    // Company data
    string CompanyName,
    string CompanySlug,
    string CompanyDescription,
    string CompanyImageUrl,
    string ContactEmail,
    string ContactPhone,
    string AddressRegion,
    string AddressCity,
    string AddressStreet,
    string AddressPostalCode,
    string MetaTitle,
    string MetaDescription,
    string MetaImageUrl,
    // Finance data
    string BankAccount,
    string BankName,
    string BankCode,
    string TaxId,
    string PaymentDetails,
    // Schedule data
    List<DayScheduleRequestDto> DaySchedules,
    // Additional info
    string AdditionalInfo
) : IRequest<Guid>;

public record DayScheduleRequestDto(
    string Day,
    TimeSpan OpenTime,
    TimeSpan CloseTime,
    bool IsClosed
);
