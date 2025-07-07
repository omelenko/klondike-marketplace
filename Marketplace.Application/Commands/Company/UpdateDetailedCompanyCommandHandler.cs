using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class UpdateDetailedCompanyCommandHandler : IRequestHandler<UpdateDetailedCompanyCommand, DetailedCompanyResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyFinanceRepository _companyFinanceRepository;
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly IMapper _mapper;

    public UpdateDetailedCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyFinanceRepository companyFinanceRepository,
        ICompanyScheduleRepository companyScheduleRepository,
        IMapper mapper)
    {
        _companyRepository = companyRepository;
        _companyFinanceRepository = companyFinanceRepository;
        _companyScheduleRepository = companyScheduleRepository;
        _mapper = mapper;
    }

    public async Task<DetailedCompanyResponse> Handle(UpdateDetailedCompanyCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо компанію
        var company = await _companyRepository.GetByIdAsync(request.Id, cancellationToken);
        if (company == null)
            throw new ArgumentException("Company not found");

        // Оновлюємо основну інформацію про компанію
        if (request.Company != null)
        {
            company.Update(
                name: request.Company.Name,
                description: request.Company.Description,
                contactEmail: new Email(request.Company.ContactEmail),
                contactPhone: new Phone(request.Company.ContactPhone),
                image: !string.IsNullOrEmpty(request.Company.ImageUrl) ? new Url(request.Company.ImageUrl) : null,
                addressRegion: request.Company.AddressRegion,
                addressCity: request.Company.AddressCity,
                addressStreet: request.Company.AddressStreet,
                addressPostalCode: request.Company.AddressPostalCode,
                metaTitle: request.Company.MetaTitle,
                metaDescription: request.Company.MetaDescription,
                metaImage: !string.IsNullOrEmpty(request.Company.MetaImageUrl) ? new Url(request.Company.MetaImageUrl) : null
            );

            company.IsFeatured = request.Company.IsFeatured;

            await _companyRepository.UpdateAsync(company, cancellationToken);
        }

        // Оновлюємо фінансову інформацію
        if (request.Finance != null)
        {
            var existingFinance = await _companyFinanceRepository.GetByCompanyIdAsync(request.Id, cancellationToken);

            if (existingFinance != null)
            {
                // Оновлюємо існуючу фінансову інформацію
                existingFinance.Update(
                    bankAccount: request.Finance.BankAccount,
                    bankName: request.Finance.BankName,
                    bankCode: request.Finance.BankCode,
                    taxId: request.Finance.TaxId,
                    paymentDetails: request.Finance.PaymentDetails
                );
                await _companyFinanceRepository.UpdateAsync(existingFinance, cancellationToken);
            }
            else
            {
                // Створюємо нову фінансову інформацію
                var newFinance = new Domain.Entities.CompanyFinance(
                    request.Id,
                    request.Finance.BankAccount,
                    request.Finance.BankName,
                    request.Finance.BankCode,
                    request.Finance.TaxId,
                    request.Finance.PaymentDetails
                );
                await _companyFinanceRepository.AddAsync(newFinance, cancellationToken);
            }
        }

        // Оновлюємо розклад
        if (request.Schedule != null && request.Schedule.Any())
        {
            // Видаляємо існуючий розклад
            var existingSchedules = await _companyScheduleRepository.GetAllAsync(
                filter: cs => cs.CompanyId == request.Id,
                cancellationToken: cancellationToken);

            foreach (var schedule in existingSchedules)
            {
                await _companyScheduleRepository.DeleteAsync(schedule.Id, cancellationToken);
            }

            // Додаємо новий розклад
            foreach (var scheduleData in request.Schedule)
            {
                // Конвертуємо string час в TimeSpan
                var openTime = TimeSpan.Parse(scheduleData.OpenTime);
                var closeTime = TimeSpan.Parse(scheduleData.CloseTime);
                var day = (Domain.Entities.Day)scheduleData.Day;

                var newSchedule = new Domain.Entities.CompanySchedule(
                    request.Id,
                    openTime,
                    closeTime,
                    scheduleData.IsClosed,
                    day
                );
                await _companyScheduleRepository.AddAsync(newSchedule, cancellationToken);
            }
        }

        // Повертаємо оновлену детальну інформацію
        var updatedCompany = await _companyRepository.GetByIdAsync(request.Id, cancellationToken);
        var response = _mapper.Map<DetailedCompanyResponse>(updatedCompany);

        // Додаємо фінансову інформацію
        var finance = await _companyFinanceRepository.GetByCompanyIdAsync(request.Id, cancellationToken);
        if (finance != null)
        {
            response.Finance = _mapper.Map<CompanyFinanceResponse>(finance);
        }

        // Додаємо розклад
        var schedules = await _companyScheduleRepository.GetAllAsync(
            filter: cs => cs.CompanyId == request.Id,
            orderBy: "Day",
            cancellationToken: cancellationToken);

        response.Schedule = _mapper.Map<List<CompanyScheduleResponse>>(schedules);

        return response;
    }
}
