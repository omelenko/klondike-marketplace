﻿using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Infrastructure.Persistence.Seeders;

public class SellerRequestSeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger _logger;

    public SellerRequestSeeder(
        MarketplaceDbContext context,
        ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(int count = 8, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking for existing SellerRequests...");

            // Check if seller requests already exist
            var existingRequests = await _context.SellerRequests.CountAsync(cancellationToken);
            if (existingRequests >= count)
            {
                _logger.LogInformation("Found {Count} existing seller requests. Skipping seeding.", existingRequests);
                return;
            }

            _logger.LogInformation("Seeding {Count} seller requests with value objects...", count);

            // Get users with Buyer role who don't already have seller requests
            var usersWithRequests = await _context.SellerRequests.Select(sr => sr.UserId).ToListAsync(cancellationToken);
            var users = await _context.Users
                .Where(u => u.Role == Role.Buyer && !usersWithRequests.Contains(u.Id))
                .Take(count)
                .ToListAsync(cancellationToken);

            if (!users.Any())
            {
                _logger.LogWarning("No buyer users available for seller requests. Skipping seeding.");
                return;
            }

            // Get admin user for approvals/rejections
            var adminUser = await _context.Users.FirstOrDefaultAsync(u => u.Role == Role.Admin, cancellationToken);
            if (adminUser == null)
            {
                _logger.LogWarning("No admin user found for approvals/rejections.");
                return;
            }

            var sellerRequests = new List<SellerRequest>();
            var random = new Random();
            var faker = new Faker("uk");

            // Calculate how many new seller requests to create
            var requestsToCreate = Math.Min(count - existingRequests, users.Count);

            // Create seller requests with different statuses
            for (int i = 0; i < requestsToCreate; i++)
            {
                var user = users[i];

                // Distribute statuses: 60% pending, 25% approved, 15% rejected
                var status = i switch
                {
                    var n when n < requestsToCreate * 0.6 => RequestStatus.Pending,
                    var n when n < requestsToCreate * 0.85 => RequestStatus.Approved,
                    _ => RequestStatus.Rejected
                };

                // Create value objects for the request
                var companyData = CreateCompanyRequestData(faker, i);
                var financeData = CreateFinanceRequestData(faker);
                var scheduleData = CreateScheduleRequestData();

                // Create seller request with proper constructor
                var sellerRequest = new SellerRequest(
                    user.Id,
                    companyData,
                    financeData,
                    scheduleData,
                    GetSampleAdditionalInfo(faker, i)
                );

                // Set creation date
                var createdAt = DateTime.UtcNow.AddDays(-random.Next(1, 30));
                sellerRequest.GetType().GetProperty("CreatedAt")?.SetValue(sellerRequest, createdAt);

                // Set approval/rejection details for non-pending requests
                if (status == RequestStatus.Approved)
                {
                    sellerRequest.Approve(adminUser.Id);
                    // Manually set the approved date
                    var approvedAt = createdAt.AddDays(random.Next(1, 5));
                    sellerRequest.GetType().GetProperty("ApprovedAt")?.SetValue(sellerRequest, approvedAt);
                }
                else if (status == RequestStatus.Rejected)
                {
                    var rejectionReason = GetSampleRejectionReason(faker);
                    sellerRequest.Reject(adminUser.Id, rejectionReason);
                    // Manually set the rejected date
                    var rejectedAt = createdAt.AddDays(random.Next(1, 5));
                    sellerRequest.GetType().GetProperty("RejectedAt")?.SetValue(sellerRequest, rejectedAt);
                }

                sellerRequests.Add(sellerRequest);
            }

            await _context.SellerRequests.AddRangeAsync(sellerRequests, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("✅ Successfully seeded {Count} seller requests", sellerRequests.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding seller requests");
            throw;
        }
    }

    private CompanyRequestData CreateCompanyRequestData(Faker faker, int index)
    {
        var companyName = faker.Company.CompanyName();
        var slug = companyName.ToLower().Replace(" ", "-").Replace(".", "").Replace(",", "");

        return new CompanyRequestData(
            name: companyName,
            slug: slug,
            description: faker.Lorem.Paragraph(3),
            imageUrl: null, // Не встановлюємо для тестування функціональності завантаження
            contactEmail: faker.Internet.Email(),
            contactPhone: faker.Phone.PhoneNumber("+380#########"),
            addressRegion: faker.Address.State(),
            addressCity: faker.Address.City(),
            addressStreet: faker.Address.StreetAddress(),
            addressPostalCode: faker.Address.ZipCode(),
            metaTitle: $"{companyName} - Найкращі товари",
            metaDescription: $"Широкий вибір товарів від {companyName}",
            metaImageUrl: null // Не встановлюємо для тестування функціональності завантаження
        );
    }

    private FinanceRequestData CreateFinanceRequestData(Faker faker)
    {
        return new FinanceRequestData(
            bankAccount: faker.Finance.Account(20),
            bankName: faker.Company.CompanyName() + " Банк",
            bankCode: faker.Random.Number(10000, 99999).ToString(),
            taxId: faker.Random.Number(100000000, 999999999).ToString(),
            paymentDetails: faker.Lorem.Sentence()
        );
    }

    private ScheduleRequestData CreateScheduleRequestData()
    {
        var daySchedules = new List<DayScheduleData>();

        // Create schedule for each day of the week
        foreach (Day day in Enum.GetValues<Day>())
        {
            var isClosed = day == Day.Sunday; // Sunday is closed
            var openTime = isClosed ? TimeSpan.Zero : TimeSpan.FromHours(9);
            var closeTime = isClosed ? TimeSpan.Zero : TimeSpan.FromHours(18);

            daySchedules.Add(new DayScheduleData(
                day: day,
                openTime: openTime,
                closeTime: closeTime,
                isClosed: isClosed
            ));
        }

        return new ScheduleRequestData(daySchedules);
    }

    private string GetSampleAdditionalInfo(Faker faker, int index)
    {
        var businessTypes = new[] {
            "технічні товари", "модний одяг", "ручні вироби", "органічна їжа",
            "спортивне обладнання", "еко-товари", "мистецтво", "меблі на замовлення",
            "рідкісні книги", "ручні прикраси", "вінтажний одяг", "декор для дому",
            "косметика", "товари для тварин", "спеціальна їжа", "дитячі іграшки"
        };

        var templates = new[] {
            "Я продаю {0} вже {1} років і хочу розширити свій бізнес онлайн. Пропоную конкурентні ціни та відмінне обслуговування клієнтів.",
            "Наш бренд {0} стабільно зростає, і ми хочемо охопити більше клієнтів через вашу платформу. Ми спеціалізуємося на якості та доступності.",
            "Я власник малого бізнесу з унікальними {0}. Вважаю, що ваша платформа ідеально підійде для демонстрації моїх товарів.",
            "Ми сімейний бізнес {0}, який прагне розширити свій вплив. Ми створюємо всі наші продукти локально та екологічно.",
            "Я продаю {0} локально вже {1} років і хочу вивести свій бізнес в онлайн. Пропоную високоякісні товари за конкурентними цінами."
        };

        var businessType = faker.PickRandom(businessTypes);
        var template = faker.PickRandom(templates);
        var years = faker.Random.Int(1, 15);

        return string.Format(template, businessType, years);
    }

    private string GetSampleRejectionReason(Faker faker)
    {
        var reasons = new[] {
            "Недостатньо інформації про компанію",
            "Неповні фінансові дані",
            "Невідповідність вимогам платформи",
            "Потрібні додаткові документи",
            "Неправильно заповнені контактні дані"
        };

        return faker.PickRandom(reasons);
    }

}
