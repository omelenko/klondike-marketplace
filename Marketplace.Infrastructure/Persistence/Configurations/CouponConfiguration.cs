using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Code)
            .HasMaxLength(50)
            .IsRequired(); 

        builder.Property(c => c.Discount)
            .IsRequired(); 

        builder.Property(c => c.DiscountType)
            .HasConversion<string>()
            .IsRequired(); 

        builder.Property(c => c.UsageLimit)
            .HasDefaultValue(null);

        builder.Property(c => c.ExpiresAt)
            .IsRequired(false);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasDefaultValue(null)
            .IsRequired(false);

        builder.Property(c => c.DiscountType)
            .HasConversion<string>(); 

        builder.HasIndex(c => c.Code).IsUnique();
    }
}
