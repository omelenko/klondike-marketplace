﻿using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Marketplace.Infrastructure;

public static class DatabaseMigrator
{
    public static void MigrateDatabase(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<MarketplaceDbContext>>();
        var context = services.GetRequiredService<MarketplaceDbContext>();

        try
        {
            logger.LogInformation("Starting database initialization...");

            // Check if the database exists
            if (!context.Database.CanConnect())
            {
                logger.LogInformation("Database does not exist. Creating database...");

                // Create the database without applying migrations
                context.Database.EnsureCreated();

                logger.LogInformation("✅ Database created successfully");
            }
            else
            {
                logger.LogInformation("Database exists. Checking for pending migrations...");

                try
                {
                    // Check if there are any pending migrations
                    var pendingMigrations = context.Database.GetPendingMigrations().ToList();

                    if (pendingMigrations.Any())
                    {
                        logger.LogWarning("There are {Count} pending migrations. Please apply them manually using 'dotnet ef database update'.", pendingMigrations.Count);
                        logger.LogWarning("Pending migrations: {Migrations}", string.Join(", ", pendingMigrations));
                        logger.LogWarning("Skipping automatic migration. The application will try to work with the current database schema.");
                    }
                    else
                    {
                        logger.LogInformation("No pending migrations found. Database is up to date.");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Error checking for pending migrations. The application will try to work with the current database schema.");
                }
            }

            logger.LogInformation("✅ Database initialization completed");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initializing the database");
            logger.LogWarning("The application will try to continue, but some features may not work correctly.");
        }
    }
}
