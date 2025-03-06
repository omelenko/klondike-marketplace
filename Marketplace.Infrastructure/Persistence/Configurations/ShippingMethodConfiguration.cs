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
public class ShippingMethodConfiguration : IEntityTypeConfiguration<ShippingMethod>
{
    public void Configure(EntityTypeBuilder<ShippingMethod> builder)
    {
        builder.HasKey(sm => sm.Id);

        builder.OwnsOne(p => p.Price, p =>
        {
            p.Property(pr => pr.Currency)
                .HasColumnName("PriceCurrency")
                .HasConversion<string>()
                .IsRequired();

            p.Property(pr => pr.Amount)
                .HasColumnName("PriceAmount")
                .IsRequired();
        });

        builder.Property(sm => sm.EstimatedDays)
            .IsRequired();

        builder.Property(sm => sm.Name)
            .HasConversion<string>()
            .IsRequired();
    }
}
