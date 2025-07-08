using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Infrastructure.Persistence.Seeders;

public class UserSeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger<UserSeeder> _logger;

    public UserSeeder(
        MarketplaceDbContext context,
        ILogger<UserSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<User>> SeedBuyerUsersAsync(int count = 5, CancellationToken cancellationToken = default)
    {
        try
        {
            // Skip table existence check - we know the table exists
            _logger.LogInformation("Checking for AspNetUsers table...");

            // Check if we already have enough buyer users
            var existingBuyerUsers = await _context.Users
                .Where(u => u.Role == Role.Buyer)
                .Take(count)
                .ToListAsync(cancellationToken);

            if (existingBuyerUsers.Count >= count)
            {
                _logger.LogInformation("Found {Count} existing buyer users. Skipping buyer user seeding.", existingBuyerUsers.Count);
                return existingBuyerUsers;
            }

            // Create additional buyer users to reach the desired count
            var usersToCreate = count - existingBuyerUsers.Count;
            _logger.LogInformation("Creating {Count} additional buyer users...", usersToCreate);

            var faker = new Faker();
            var newUsers = new List<User>();

            for (int i = 0; i < usersToCreate; i++)
            {
                var firstName = faker.Name.FirstName();
                var lastName = faker.Name.LastName();
                var username = faker.Internet.UserName(firstName, lastName);
                var email = faker.Internet.Email(firstName, lastName);

                // Генеруємо випадковий телефон у форматі +380XXXXXXXXX
                var phoneNumber = "+380" + faker.Random.Number(100000000, 999999999).ToString();
                var phone = new Phone(phoneNumber);

                // Випадково вибираємо Gender та Language
                var gender = faker.PickRandom<Gender>();
                var language = faker.PickRandom<Language>();

                var user = new User(
                    username,
                    new Email(email),
                    new Password("Password123!"),
                    Role.Buyer,
                    phone,
                    gender,
                    language,
                    firstName,
                    lastName
                )
                {
                    Id = Guid.NewGuid(),
                    EmailConfirmedAt = DateTime.UtcNow,
                    IsApproved = true,
                    ApprovedAt = DateTime.UtcNow,
                    LastSeenAt = DateTime.UtcNow
                };

                newUsers.Add(user);
            }

            await _context.Users.AddRangeAsync(newUsers, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully created {Count} buyer users", newUsers.Count);

            // Return all buyer users (existing + newly created)
            return existingBuyerUsers.Concat(newUsers).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding buyer users");
            throw;
        }
    }

    public async Task<User> EnsureAdminUserExistsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Skip table existence check - we know the table exists
            _logger.LogInformation("Checking for AspNetUsers table for admin user...");

            // Check if admin user exists
            var adminUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Role == Role.Admin, cancellationToken);

            if (adminUser != null)
            {
                _logger.LogInformation("Admin user already exists.");
                return adminUser;
            }

            // Create default admin user
            adminUser = new User(
                "admin",
                new Email("admin@marketplace.com"),
                new Password("Admin123!"),
                Role.Admin,
                new Phone("+380501234567"), // Статичний телефон для адміна
                Gender.Male, // Статичний gender для адміна
                Language.Ukrainian, // Статична мова для адміна
                "Admin", // FirstName
                "User" // LastName
            )
            {
                Id = Guid.NewGuid(),
                EmailConfirmedAt = DateTime.UtcNow,
                IsApproved = true,
                ApprovedAt = DateTime.UtcNow,
                LastSeenAt = DateTime.UtcNow
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Default admin user created:");
            _logger.LogInformation("Username: {Username}", adminUser.Username);
            _logger.LogInformation("Password: Admin123!");
            _logger.LogInformation("Email: {Email}", adminUser.Email);

            return adminUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating admin user");
            throw;
        }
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
