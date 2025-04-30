using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.DatabaseSeeder;

public class DatabaseSeeder
{
    private readonly MarketplaceDbContext _context;

    public DatabaseSeeder(MarketplaceDbContext context)
    {
        _context = context;
    }

    public void Seed(int count = 10)
    {
        // Create admin user if it doesn't exist
        CreateAdminUserIfNotExists();

        // Перевірка, чи є вже дані
        if (_context.Addresses.Any())
        {
            Console.WriteLine("Database already seeded.");
            return;
        }

        // Налаштування генератора фейкових даних для Address
        var addressFaker = new Faker<Address>()
            .CustomInstantiator(f => new Address(new AddressVO(
                region: f.Address.State(),           // Регіон
                city: f.Address.City(),              // Місто
                street: f.Address.StreetName(),      // Вулиця
                postalCode: f.Address.ZipCode("#####")      // Поштовий код
            )))
            .RuleFor(a => a.Id, f => Guid.NewGuid()); // Унікальний ID

        // Генерація даних
        var addresses = addressFaker.Generate(count);

        // Додавання до бази
        _context.Addresses.AddRange(addresses);
        _context.SaveChanges();

        Console.WriteLine($"Seeded {count} addresses.");
    }

    private void CreateAdminUserIfNotExists()
    {
        // Check if admin user exists
        var adminExists = _context.Users.Any(u => u.Role == Role.Admin);

        if (!adminExists)
        {
            // Create default admin user
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = new Email("admin@marketplace.com"),
                Password = new Password("Admin123!"),
                Role = Role.Admin,
                EmailConfirmedAt = DateTime.UtcNow,
                IsApproved = true,
                ApprovedAt = DateTime.UtcNow,
                LastSeenAt = DateTime.UtcNow
            };

            _context.Users.Add(adminUser);
            _context.SaveChanges();

            Console.WriteLine("Default admin user created:");
            Console.WriteLine($"Username: {adminUser.Username}");
            Console.WriteLine($"Password: Admin123!");
            Console.WriteLine($"Email: {adminUser.Email}");
        }
        else
        {
            Console.WriteLine("Admin user already exists.");
        }
    }
}
