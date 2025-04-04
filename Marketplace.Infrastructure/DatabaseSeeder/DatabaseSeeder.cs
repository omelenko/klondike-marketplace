using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;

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
}
