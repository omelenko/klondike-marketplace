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
public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.HasKey(f => f.Id);

        /*builder.Property(f => f.Id)
            .ValueGeneratedNever();*/
        builder.Property(c => c.UserId)
            .IsRequired();

        builder.HasOne(f => f.User)
            .WithMany(/*u => u.Favorites*/)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsOne(c => c.Address, a =>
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

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.Property(f => f.UpdatedAt)
            .IsRequired(false);

    }
}
