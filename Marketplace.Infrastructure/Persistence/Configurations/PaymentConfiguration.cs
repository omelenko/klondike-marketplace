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
class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);

        //builder.Property(p => p.Id)
        //    .ValueGeneratedNever();

        builder.Property(c => c.OrderId)
            .IsRequired();

        builder.HasOne(p => p.Order)
            .WithMany(/*o => o.Payments*/)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(p => p.PaymentMethod)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(p => p.Amount, p =>
        {
            p.Property(pr => pr.Currency)
                .HasConversion<string>()
                .IsRequired();

            p.Property(pr => pr.Amount)
                .IsRequired();
        });

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired(false);
    }
}
