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
class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.HasKey(pi => pi.Id);

        builder.Property(pi => pi.ProductId)
            .IsRequired();

        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(pi => pi.Image)
            .HasConversion(i => i.Value, a => new Url(a))
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(pi => pi.Order)
            .HasDefaultValue(0);

        builder.Property(pi => pi.IsMain)
            .HasDefaultValue(false);

        builder.Property(pi => pi.AltText)
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(pi => pi.CreatedAt)
            .IsRequired();

        // Index for better performance
        builder.HasIndex(pi => new { pi.ProductId, pi.Order });
        builder.HasIndex(pi => new { pi.ProductId, pi.IsMain });
    }
}
