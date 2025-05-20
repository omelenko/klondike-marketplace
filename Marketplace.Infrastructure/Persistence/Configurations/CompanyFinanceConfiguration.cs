﻿using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;

public class CompanyFinanceConfiguration : IEntityTypeConfiguration<CompanyFinance>
{
    public void Configure(EntityTypeBuilder<CompanyFinance> builder)
    {
        builder.HasKey(cf => cf.Id);

        builder.Property(cf => cf.CompanyId)
            .IsRequired();

        builder.HasOne(cf => cf.Company)
            .WithMany()
            .HasForeignKey(cf => cf.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(cf => cf.BankAccount)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(cf => cf.BankName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(cf => cf.BankCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(cf => cf.TaxId)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(cf => cf.PaymentDetails)
            .HasMaxLength(500);

        builder.Property(cf => cf.CreatedAt)
            .IsRequired();

        builder.Property(cf => cf.UpdatedAt)
            .IsRequired(false);
    }
}
