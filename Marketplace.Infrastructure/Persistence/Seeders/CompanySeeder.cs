﻿using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Marketplace.Infrastructure.Persistence.Seeders;

public class CompanySeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger<CompanySeeder> _logger;

    public CompanySeeder(
        MarketplaceDbContext context,
        ILogger<CompanySeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Company>> SeedCompaniesAsync(int count = 5, CancellationToken cancellationToken = default)
    {
        try
        {
            // Skip table existence check - we know the table exists
            _logger.LogInformation("Checking for Companies table...");

            // Debug: Print all tables in the database
            try {
                var sql = @"
                    SELECT table_name
                    FROM information_schema.tables
                    WHERE table_schema = 'public';";

                var tables = _context.Database.ExecuteSqlRaw(sql);
                _logger.LogInformation("Found {Count} tables in the database", tables);
            } catch (Exception ex) {
                _logger.LogError(ex, "Error listing tables");
            }

            // Check if we already have enough companies
            var existingCompanies = await _context.Companies
                .Take(count)
                .ToListAsync(cancellationToken);

            if (existingCompanies.Count >= count)
            {
                _logger.LogInformation("Found {Count} existing companies. Skipping company seeding.", existingCompanies.Count);
                return existingCompanies;
            }

            // Create additional companies to reach the desired count
            var companiesToCreate = count - existingCompanies.Count;
            _logger.LogInformation("Creating {Count} additional companies...", companiesToCreate);

            var faker = new Faker();
            var newCompanies = new List<Company>();

            // Знаходимо адміністратора для затвердження компаній
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Role == Role.Admin, cancellationToken);

            for (int i = 0; i < companiesToCreate; i++)
            {
                var companyName = faker.Company.CompanyName();
                var slug = new Slug(GenerateSlug(companyName));
                var description = faker.Company.CatchPhrase();
                // Не встановлюємо imageUrl для тестування функціональності завантаження
                var email = new Email(faker.Internet.Email());
                var phone = new Phone("+380" + faker.Random.Number(100000000, 999999999).ToString());

                var address = new AddressVO(
                    region: faker.Address.State(),
                    city: faker.Address.City(),
                    street: faker.Address.StreetAddress(),
                    postalCode: faker.Address.ZipCode("#####")
                );

                var meta = new Meta(
                    title: companyName,
                    description: faker.Lorem.Sentence()
                    // Не встановлюємо image для тестування функціональності завантаження
                );

                // Create company using reflection since the constructor might be private
                var company = CreateCompany(
                    companyName,
                    slug,
                    description,
                    null, // Не встановлюємо imageUrl
                    email,
                    phone,
                    address,
                    meta,
                    admin?.Id // Передаємо ID адміністратора для затвердження
                );

                newCompanies.Add(company);
            }

            await _context.Companies.AddRangeAsync(newCompanies, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully created {Count} companies", newCompanies.Count);

            // Return all companies (existing + newly created)
            return existingCompanies.Concat(newCompanies).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding companies");
            throw;
        }
    }

    private Company CreateCompany(
        string name,
        Slug slug,
        string description,
        Url? image,
        Email contactEmail,
        Phone contactPhone,
        AddressVO address,
        Meta meta,
        Guid? adminId = null)
    {
        // Try to use the public constructor first
        try
        {
            return new Company(
                name,
                slug,
                description,
                image,
                contactEmail,
                contactPhone,
                address,
                meta
            );
        }
        catch
        {
            // If public constructor fails, try using reflection with the private constructor
            var constructor = typeof(Company)
                .GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
                .FirstOrDefault(c => c.GetParameters().Length == 0);

            if (constructor == null)
            {
                throw new InvalidOperationException("Could not find a suitable constructor for Company");
            }

            var company = (Company)constructor.Invoke(null);

            // Set properties using reflection
            typeof(Company).GetProperty("Id").SetValue(company, Guid.NewGuid());
            typeof(Company).GetProperty("Name").SetValue(company, name);
            typeof(Company).GetProperty("Slug").SetValue(company, slug);
            typeof(Company).GetProperty("Description").SetValue(company, description);
            typeof(Company).GetProperty("Image").SetValue(company, image);
            typeof(Company).GetProperty("ContactEmail").SetValue(company, contactEmail);
            typeof(Company).GetProperty("ContactPhone").SetValue(company, contactPhone);
            typeof(Company).GetProperty("Address").SetValue(company, address);
            typeof(Company).GetProperty("Meta").SetValue(company, meta);
            typeof(Company).GetProperty("ApprovedAt").SetValue(company, DateTime.UtcNow);
            typeof(Company).GetProperty("IsFeatured").SetValue(company, false);

            // Встановлюємо ApprovedByUserId, якщо є адміністратор
            if (adminId.HasValue)
            {
                typeof(Company).GetProperty("ApprovedByUserId").SetValue(company, adminId.Value);
            }

            return company;
        }
    }

    private string GenerateSlug(string text)
    {
        // Convert to lowercase
        text = text.ToLowerInvariant();

        // Remove special characters
        text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\s-]", "");

        // Replace spaces with hyphens
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");

        // Remove multiple hyphens
        text = System.Text.RegularExpressions.Regex.Replace(text, @"-+", "-");

        // Trim hyphens from start and end
        text = text.Trim('-');

        // Ensure it's not too long
        if (text.Length > Slug.MaxLength)
        {
            text = text.Substring(0, Slug.MaxLength);
        }

        return text;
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

