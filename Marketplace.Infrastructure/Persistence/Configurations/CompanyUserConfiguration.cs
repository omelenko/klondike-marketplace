using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class CompanyUserConfiguration : IEntityTypeConfiguration<CompanyUser>
{
    public void Configure(EntityTypeBuilder<CompanyUser> builder)
    {
        builder.HasKey(cu => cu.Id);

        builder.HasOne(cu => cu.Company)
            .WithMany(/*c => c.CompanyUsers*/)
            .HasForeignKey(cu => cu.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cu => cu.User)
            .WithMany(/*u => u.CompanyUsers*/)
            .HasForeignKey(cu => cu.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(cu => cu.IsOwner)
            .IsRequired();

        // Унікальний індекс для пари CompanyId + UserId
        builder.HasIndex(cu => new { cu.CompanyId, cu.UserId })
            .IsUnique();

        //Якщо потрібно мати тільки одного власника
        //builder.HasIndex(cu => new { cu.CompanyId, cu.IsOwner })
        //   .IsUnique()
        //   .HasFilter("IsOwner = 1");

    }
}
