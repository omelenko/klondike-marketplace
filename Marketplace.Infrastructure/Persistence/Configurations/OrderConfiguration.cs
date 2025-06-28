using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        /*builder.Property(o => o.Id)
            .ValueGeneratedNever();*/

        builder.Property(c => c.CustomerId)
            .IsRequired();

        builder.HasOne(o => o.Customer)
            .WithMany(/*u => u.Orders*/)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.OwnsOne(p => p.TotalPrice, p =>
        {
            p.Property(pr => pr.Currency)
                .HasConversion<string>()
                .IsRequired();

            p.Property(pr => pr.Amount)
                .IsRequired();
        });

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(o => o.Notes)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(o => o.PostalCode)
            .HasMaxLength(20)
            .IsRequired(false);

        // Додаємо індекси для оптимізації запитів
        builder.HasIndex(o => o.CustomerId)
            .HasDatabaseName("IX_Orders_CustomerId");

        builder.HasIndex(o => o.Status)
            .HasDatabaseName("IX_Orders_Status");

        builder.HasIndex(o => o.CreatedAt)
            .HasDatabaseName("IX_Orders_CreatedAt");

        // Композитний індекс для пагінації
        builder.HasIndex(o => new { o.CreatedAt, o.Status })
            .HasDatabaseName("IX_Orders_CreatedAt_Status");

        builder.Property(c => c.ShippingAddressId)
            .IsRequired();

        builder.HasOne(o => o.ShippingAddress)
            .WithMany()
            .HasForeignKey(o => o.ShippingAddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.ShippingMethodId)
            .IsRequired();

        builder.HasOne(o => o.ShippingMethod)
            .WithMany()
            .HasForeignKey(o => o.ShippingMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.CreatedAt)
            .IsRequired();
    }
}
