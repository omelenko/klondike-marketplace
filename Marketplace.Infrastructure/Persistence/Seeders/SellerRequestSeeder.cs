﻿using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Marketplace.Infrastructure.Persistence.Seeders;

public class SellerRequestSeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger<SellerRequestSeeder> _logger;
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly UserSeeder _userSeeder;
    private readonly CompanySeeder _companySeeder;

    public SellerRequestSeeder(
        MarketplaceDbContext context,
        ILogger<SellerRequestSeeder> logger,
        IUserRepository userRepository,
        ICompanyRepository companyRepository,
        UserSeeder userSeeder,
        CompanySeeder companySeeder)
    {
        _context = context;
        _logger = logger;
        _userRepository = userRepository;
        _companyRepository = companyRepository;
        _userSeeder = userSeeder;
        _companySeeder = companySeeder;
    }

    public async Task SeedAsync(int count = 8, CancellationToken cancellationToken = default)
    {
        try
        {
            // Skip table existence check - we know the table exists
            _logger.LogInformation("Checking for SellerRequests table...");

            // Check if seller requests already exist
            var existingRequests = await _context.SellerRequests.CountAsync(cancellationToken);
            if (existingRequests >= count)
            {
                _logger.LogInformation("Found {Count} existing seller requests. Skipping seeding.", existingRequests);
                return;
            }

            _logger.LogInformation("Seeding {Count} fake seller applications directly...", count);

            // Get users with Buyer role
            var users = await _context.Users
                .Where(u => u.Role == Role.Buyer)
                .Take(count)
                .ToListAsync(cancellationToken);

            if (!users.Any())
            {
                _logger.LogWarning("No buyer users available for seller requests. Skipping seeding.");
                return;
            }

            // Create sample seller requests
            var sellerRequests = new List<SellerRequest>();
            var random = new Random();
            var faker = new Faker();

            // Calculate how many new seller requests to create
            var requestsToCreate = count - existingRequests;

            // Create seller requests with different statuses
            for (int i = 0; i < requestsToCreate; i++)
            {
                var user = users[i % users.Count];

                // Distribute statuses: 60% pending, 25% approved, 15% rejected
                var status = i switch
                {
                    var n when n < requestsToCreate * 0.6 => RequestStatus.Pending,
                    var n when n < requestsToCreate * 0.85 => RequestStatus.Approved,
                    _ => RequestStatus.Rejected
                };

                // Create seller request using reflection since the constructor is private
                var sellerRequest = CreateSellerRequest(
                    user.Id,
                    Guid.NewGuid(), // Generate a random GUID for company ID
                    GetSampleAdditionalInfo(i),
                    status
                );

                // Set creation date
                var createdAt = DateTime.UtcNow.AddDays(-random.Next(1, 30));
                typeof(SellerRequest)
                    .GetProperty("CreatedAt")
                    .SetValue(sellerRequest, createdAt);

                // Set store name
                typeof(SellerRequest)
                    .GetProperty("StoreName")
                    .SetValue(sellerRequest, faker.Company.CompanyName());

                // Set description
                typeof(SellerRequest)
                    .GetProperty("Description")
                    .SetValue(sellerRequest, faker.Lorem.Paragraph());

                // Set approval/rejection details for non-pending requests
                if (status == RequestStatus.Approved)
                {
                    var approvedAt = createdAt.AddDays(random.Next(1, 5));
                    var adminId = GetRandomAdminId();

                    // Use reflection to set the properties
                    typeof(SellerRequest)
                        .GetProperty("ApprovedAt")
                        .SetValue(sellerRequest, approvedAt);

                    typeof(SellerRequest)
                        .GetProperty("ApprovedByUser")
                        .SetValue(sellerRequest, adminId);
                }
                else if (status == RequestStatus.Rejected)
                {
                    var rejectedAt = createdAt.AddDays(random.Next(1, 5));
                    var adminId = GetRandomAdminId();

                    // Use reflection to set the properties
                    typeof(SellerRequest)
                        .GetProperty("RejectedAt")
                        .SetValue(sellerRequest, rejectedAt);

                    typeof(SellerRequest)
                        .GetProperty("RejectedByUser")
                        .SetValue(sellerRequest, adminId);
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

    private SellerRequest CreateSellerRequest(Guid userId, Guid companyId, string additionalInfo, RequestStatus status)
    {
        // Create a new instance using the private constructor via reflection
        var constructor = typeof(SellerRequest)
            .GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
            .FirstOrDefault(c => c.GetParameters().Length == 0);

        var sellerRequest = (SellerRequest)constructor.Invoke(null);

        // Set the properties using reflection
        typeof(SellerRequest).GetProperty("Id").SetValue(sellerRequest, Guid.NewGuid());
        typeof(SellerRequest).GetProperty("UserId").SetValue(sellerRequest, userId);
        typeof(SellerRequest).GetProperty("CompanyId").SetValue(sellerRequest, companyId);
        typeof(SellerRequest).GetProperty("AdditionalInformation").SetValue(sellerRequest, additionalInfo);
        typeof(SellerRequest).GetProperty("Status").SetValue(sellerRequest, status);

        return sellerRequest;
    }

    private string GetSampleAdditionalInfo(int index)
    {
        var faker = new Faker();

        // Create a list of business types for variety
        var businessTypes = new[] {
            "tech products", "fashion items", "handcrafted goods", "organic food",
            "sports equipment", "eco-friendly products", "artwork", "custom furniture",
            "rare books", "handmade jewelry", "vintage clothing", "home decor",
            "beauty products", "pet supplies", "specialty foods", "children's toys"
        };

        // Create a list of template sentences
        var templates = new[] {
            "I've been selling {0} for {1} years and want to expand my business online. I offer competitive prices and excellent customer service.",
            "Our {0} brand has been growing steadily, and we're looking to reach more customers through your platform. We specialize in quality and affordability.",
            "I'm a small business owner with unique {0}. I believe your platform would be perfect for showcasing my products.",
            "We are a family-owned {0} business looking to expand our reach. We create all our products locally and sustainably.",
            "I've been selling {0} locally for {1} years and want to take my business online. I offer high-quality products at competitive prices.",
            "Our company specializes in {0}. We've been in business for {1} years and have a loyal customer base.",
            "I'm a {0} seller looking to expand my online presence. I believe your platform would be perfect for reaching more customers.",
            "We manufacture custom {0} and are looking to expand our online presence. We offer unique designs and high-quality craftsmanship.",
            "I'm a {0} dealer with over {1} items in stock and am looking to reach more collectors and enthusiasts.",
            "Our company sells {0} created by local artisans. We're looking to expand our reach and support more local creators."
        };

        // Select a business type and template
        var businessType = businessTypes[faker.Random.Int(0, businessTypes.Length - 1)];
        var template = templates[faker.Random.Int(0, templates.Length - 1)];
        var years = faker.Random.Int(1, 15);
        var items = faker.Random.Int(50, 5000);

        // Format the template with the business type and random number
        return string.Format(template, businessType, years, items);
    }

    private Guid GetRandomAdminId()
    {
        // Try to get an admin user, or create a default admin ID if none exists
        var adminUser = _context.Users.FirstOrDefault(u => u.Role == Role.Admin);
        return adminUser?.Id ?? Guid.Parse("00000000-0000-0000-0000-000000000001");
    }

    private bool TableExists(string tableName)
    {
        try
        {
            // For PostgreSQL, we can check if the table exists in the information_schema
            // Using LOWER() for case-insensitive comparison
            var sql = @"
                SELECT EXISTS (
                    SELECT FROM information_schema.tables
                    WHERE table_schema = 'public'
                    AND LOWER(table_name) = LOWER(@tableName)
                );";

            // Execute the raw SQL query with parameters
            var result = _context.Database.ExecuteSqlRaw(sql, new Npgsql.NpgsqlParameter("@tableName", tableName));

            return result == 1; // 1 means the table exists
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if table {TableName} exists", tableName);
            return false;
        }
    }
}
