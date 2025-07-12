using Marketplace.Domain.Repositories;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Application.Utils;
using Marketplace.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Обробник команди схвалення запиту на роль продавця адміністратором або модератором
/// </summary>
public class AdminApproveSellerRequestCommandHandler : IRequestHandler<AdminApproveSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly MarketplaceDbContext _dbContext;
    private readonly ILogger<AdminApproveSellerRequestCommandHandler> _logger;
    private readonly IMediator _mediator;

    public AdminApproveSellerRequestCommandHandler(
        ISellerRequestRepository repository,
        IUserRepository userRepository,
        MarketplaceDbContext dbContext,
        ILogger<AdminApproveSellerRequestCommandHandler> logger,
        IMediator mediator)
    {
        _repository = repository;
        _userRepository = userRepository;
        _dbContext = dbContext;
        _logger = logger;
        _mediator = mediator;
    }

    /// <summary>
    /// Перевіряє, чи можна схвалити запит на роль продавця
    /// </summary>
    private static bool CanApproveRequest(Domain.Entities.SellerRequest sellerRequest)
    {
        return sellerRequest.Status == Domain.Entities.RequestStatus.Pending;
    }

    public async Task<bool> Handle(AdminApproveSellerRequestCommand request, CancellationToken cancellationToken)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _logger.LogInformation("Attempting to approve seller request {RequestId} by admin {AdminId}",
                request.RequestId, request.AdminId);

            // Отримуємо та валідуємо запит на роль продавця
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
            {
                _logger.LogWarning("Seller request {RequestId} not found", request.RequestId);
                return false;
            }

            if (!CanApproveRequest(sellerRequest))
            {
                _logger.LogWarning("Seller request {RequestId} cannot be approved. Current status: {Status}",
                    request.RequestId, sellerRequest.Status);
                return false;
            }

            // Отримуємо користувача
            var user = await _userRepository.GetByIdAsync(sellerRequest.UserId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found for seller request {RequestId}",
                    sellerRequest.UserId, request.RequestId);
                return false;
            }

            // Створюємо компанію з даних запиту
            var company = await CreateCompanyFromRequest(sellerRequest, request.AdminId, cancellationToken);
            if (company == null)
            {
                _logger.LogError("Failed to create company from seller request {RequestId}", request.RequestId);
                return false;
            }

            // Зберігаємо компанію для отримання ID
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogDebug("Company {CompanyId} created for seller request {RequestId}",
                company.Id, request.RequestId);

            // Створюємо пов'язані дані компанії
            await CreateCompanyFinanceFromRequest(company.Id, sellerRequest.FinanceRequestData, cancellationToken);
            await CreateCompanyScheduleFromRequest(company.Id, sellerRequest.ScheduleRequestData, cancellationToken);

            // Переміщуємо файли з тимчасової папки до папки компанії
            var moveFilesCommand = new MoveSellerRequestFilesToCompanyCommand(request.RequestId, company.Id);
            await _mediator.Send(moveFilesCommand, cancellationToken);

            // Оновлюємо роль користувача та схвалюємо запит
            user.UpdateRole(Domain.Entities.Role.Seller);
            sellerRequest.Approve(request.AdminId);

            _dbContext.Users.Update(user);
            _dbContext.SellerRequests.Update(sellerRequest);

            // Зберігаємо зміни
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Додаємо користувача до компанії як власника
            var companyUser = new Domain.Entities.CompanyUser(
                company.Id,
                sellerRequest.UserId,
                true // Власник
            );

            await _dbContext.CompanyUsers.AddAsync(companyUser, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Підтверджуємо транзакцію
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Successfully approved seller request {RequestId} and created company {CompanyId}",
                request.RequestId, company.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving seller request {RequestId}", request.RequestId);
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }
    }

    /// <summary>
    /// Створює компанію з даних запиту на роль продавця
    /// </summary>
    private async Task<Domain.Entities.Company?> CreateCompanyFromRequest(
        Domain.Entities.SellerRequest sellerRequest,
        Guid adminId,
        CancellationToken cancellationToken)
    {
        try
        {
            var companyData = sellerRequest.CompanyRequestData;
            if (companyData == null)
            {
                _logger.LogWarning("CompanyRequestData is null for seller request {RequestId}", sellerRequest.Id);
                return null;
            }

            // Генеруємо валідний слаг з назви компанії
            var validSlug = SlugGenerator.GenerateSlug(companyData.Name);

            var company = new Domain.Entities.Company(
                companyData.Name,
                new Domain.ValueObjects.Slug(validSlug),
                companyData.Description,
                new Domain.ValueObjects.Url(companyData.ImageUrl),
                new Domain.ValueObjects.Email(companyData.ContactEmail),
                new Domain.ValueObjects.Phone(companyData.ContactPhone),
                new Domain.ValueObjects.AddressVO(
                    companyData.AddressRegion,
                    companyData.AddressCity,
                    companyData.AddressStreet,
                    companyData.AddressPostalCode
                ),
                new Domain.ValueObjects.Meta(
                    companyData.MetaTitle,
                    companyData.MetaDescription,
                    !string.IsNullOrEmpty(companyData.MetaImageUrl) ? new Domain.ValueObjects.Url(companyData.MetaImageUrl) : null
                )
            );

            // Схвалюємо компанію одразу при створенні
            company.Approve(adminId);
            await _dbContext.Companies.AddAsync(company, cancellationToken);

            return company;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating company from seller request {RequestId}", sellerRequest.Id);
            return null;
        }
    }

    /// <summary>
    /// Створює фінансові дані компанії з даних запиту
    /// </summary>
    private async Task CreateCompanyFinanceFromRequest(
        Guid companyId,
        Domain.ValueObjects.FinanceRequestData financeRequestData,
        CancellationToken cancellationToken)
    {
        try
        {
            var companyFinance = new Domain.Entities.CompanyFinance(
                companyId,
                financeRequestData.BankAccount,
                financeRequestData.BankName,
                financeRequestData.BankCode,
                financeRequestData.TaxId,
                financeRequestData.PaymentDetails
            );

            await _dbContext.CompanyFinances.AddAsync(companyFinance, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to create company finance for company {CompanyId}", companyId);
        }
    }

    /// <summary>
    /// Створює розклад компанії з даних запиту
    /// </summary>
    private async Task CreateCompanyScheduleFromRequest(
        Guid companyId,
        Domain.ValueObjects.ScheduleRequestData scheduleRequestData,
        CancellationToken cancellationToken)
    {
        try
        {
            foreach (var daySchedule in scheduleRequestData.DaySchedules)
            {
                var schedule = new Domain.Entities.CompanySchedule(
                    companyId,
                    daySchedule.OpenTime,
                    daySchedule.CloseTime,
                    daySchedule.IsClosed,
                    daySchedule.Day
                );

                await _dbContext.CompanySchedules.AddAsync(schedule, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to create company schedule for company {CompanyId}", companyId);
        }
    }


}
