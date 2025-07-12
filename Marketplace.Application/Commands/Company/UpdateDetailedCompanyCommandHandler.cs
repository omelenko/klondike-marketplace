using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.Company;

public class UpdateDetailedCompanyCommandHandler : IRequestHandler<UpdateDetailedCompanyCommand, DetailedCompanyResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyFinanceRepository _companyFinanceRepository;
    private readonly ICompanyScheduleRepository _companyScheduleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateDetailedCompanyCommandHandler> _logger;
    private readonly MarketplaceDbContext _context;

    public UpdateDetailedCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyFinanceRepository companyFinanceRepository,
        ICompanyScheduleRepository companyScheduleRepository,
        IMapper mapper,
        ILogger<UpdateDetailedCompanyCommandHandler> logger,
        MarketplaceDbContext context)
    {
        _companyRepository = companyRepository;
        _companyFinanceRepository = companyFinanceRepository;
        _companyScheduleRepository = companyScheduleRepository;
        _mapper = mapper;
        _logger = logger;
        _context = context;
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
            // Оновлюємо основні поля
            company.UpdateName(request.Company.Name);
            company.UpdateDescription(request.Company.Description);
            company.UpdateContactEmail(new Email(request.Company.ContactEmail));
            company.UpdateContactPhone(new Phone(request.Company.ContactPhone));

            // Оновлюємо зображення (завжди, навіть якщо null - для видалення)
            var newImageUrl = !string.IsNullOrEmpty(request.Company.ImageUrl) ? new Url(request.Company.ImageUrl) : null;
            _logger.LogInformation($"[DEBUG] Updating company image: '{request.Company.ImageUrl}' -> {(newImageUrl?.Value ?? "NULL")}");
            company.UpdateImage(newImageUrl);

            // Оновлюємо адресу
            company.UpdateAddress(new AddressVO(
                request.Company.AddressRegion,
                request.Company.AddressCity,
                request.Company.AddressStreet,
                request.Company.AddressPostalCode));

            // Завжди оновлюємо мета-інформацію (включаючи випадки видалення мета-зображення)
            var newMetaImageUrl = !string.IsNullOrEmpty(request.Company.MetaImageUrl) ? new Url(request.Company.MetaImageUrl) : null;
            _logger.LogInformation($"[DEBUG] Updating company meta image: '{request.Company.MetaImageUrl}' -> {(newMetaImageUrl?.Value ?? "NULL")}");

            company.UpdateMeta(new Domain.ValueObjects.Meta(
                request.Company.MetaTitle ?? company.Meta.Title,
                request.Company.MetaDescription ?? company.Meta.Description,
                newMetaImageUrl));

            company.IsFeatured = request.Company.IsFeatured;

            _logger.LogInformation($"[DEBUG] Before save - Company image: {(company.Image?.Value ?? "NULL")}, Meta image: {(company.Meta.Image?.Value ?? "NULL")}");

            // Явно позначаємо entity як змінене для EF
            _context.Entry(company).State = EntityState.Modified;
            _logger.LogInformation($"[DEBUG] Marked Company entity as modified");

            await _companyRepository.UpdateAsync(company, cancellationToken);
            _logger.LogInformation($"[DEBUG] After save - Company updated successfully");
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
