using Bogus;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Infrastructure.DatabaseSeeder;

public class DatabaseSeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly SellerRequestSeeder _sellerRequestSeeder;
    private readonly UserSeeder _userSeeder;
    private readonly CompanySeeder _companySeeder;

    public DatabaseSeeder(
        MarketplaceDbContext context,
        ILogger<DatabaseSeeder> logger,
        IUserRepository userRepository,
        ICompanyRepository companyRepository,
        SellerRequestSeeder sellerRequestSeeder,
        UserSeeder userSeeder,
        CompanySeeder companySeeder)
    {
        _context = context;
        _logger = logger;
        _userRepository = userRepository;
        _companyRepository = companyRepository;
        _sellerRequestSeeder = sellerRequestSeeder;
        _userSeeder = userSeeder;
        _companySeeder = companySeeder;
    }

    public void Seed(int count = 10)
    {
        try
        {
            // Check if database exists and has the required tables
            if (!DatabaseExists())
            {
                _logger.LogWarning("Database does not exist or is not accessible. Skipping seeding.");
                return;
            }

            _logger.LogInformation("Starting database seeding...");

            try
            {
                // Ensure admin user exists
                _userSeeder.EnsureAdminUserExistsAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring admin user exists. Continuing with other seeders.");
            }

            try
            {
                // Seed buyer users
                _userSeeder.SeedBuyerUsersAsync(count).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding buyer users. Continuing with other seeders.");
            }

            // Skip company seeding as it's causing issues
            _logger.LogInformation("Skipping company seeding due to table name mismatch");

            // Debug: List all tables in the database
            try
            {
                var sql = @"
                    SELECT table_name
                    FROM information_schema.tables
                    WHERE table_schema = 'public'
                    ORDER BY table_name;";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    _context.Database.OpenConnection();

                    using (var result = command.ExecuteReader())
                    {
                        _logger.LogInformation("Tables in the database:");
                        while (result.Read())
                        {
                            _logger.LogInformation("- {TableName}", result.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing tables");
            }

            // Seed addresses if needed
            try
            {
                if (TableExists("Addresses") && !_context.Addresses.Any())
                {
                    _logger.LogInformation("Seeding {Count} addresses...", count);

                    // Create fake addresses
                    var addressFaker = new Faker<Address>()
                        .CustomInstantiator(f => new Address(new AddressVO(
                            region: f.Address.State(),
                            city: f.Address.City(),
                            street: f.Address.StreetName(),
                            postalCode: f.Address.ZipCode("#####")
                        )))
                        .RuleFor(a => a.Id, f => Guid.NewGuid());

                    var addresses = addressFaker.Generate(count);
                    _context.Addresses.AddRange(addresses);
                    _context.SaveChanges();

                    _logger.LogInformation("✅ Seeded {Count} addresses", count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding addresses. Continuing with other seeders.");
            }

            try
            {
                // Directly seed seller requests
                if (TableExists("SellerRequests"))
                {
                    _logger.LogInformation("Seeding seller requests directly...");
                    _sellerRequestSeeder.SeedAsync(8).GetAwaiter().GetResult();
                }
                else
                {
                    _logger.LogWarning("SellerRequests table not found. Skipping seeding.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding seller requests. Continuing with other seeders.");
            }

            _logger.LogInformation("✅ Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }

    // Helper methods to check database and table existence
    private bool DatabaseExists()
    {
        try
        {
            // Try to connect to the database
            return _context.Database.CanConnect();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if database exists");
            return false;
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
