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
class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(a => a.Id);

        // Додаємо зв'язок з користувачем
        builder.Property(a => a.UserId)
            .IsRequired(false);

        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(c => c.AddressVO, a =>
        {
            a.Property(ad => ad.Region)
                .HasColumnName("AddressRegion")
                .HasMaxLength(AddressVO.MaxLength)
                .IsRequired();

            a.Property(ad => ad.City)
                .HasColumnName("AddressCity")
                .HasMaxLength(AddressVO.MaxLength)
                .IsRequired();

            a.Property(ad => ad.Street)
                .HasColumnName("AddressStreet")
                .HasMaxLength(AddressVO.MaxLengthStreet)
                .IsRequired();

            a.Property(ad => ad.PostalCode)
                .HasColumnName("AddressPostalCode")
                .HasMaxLength(AddressVO.MaxLengthPostalCode)
                .IsRequired();
        });

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired(false);
    }
}
