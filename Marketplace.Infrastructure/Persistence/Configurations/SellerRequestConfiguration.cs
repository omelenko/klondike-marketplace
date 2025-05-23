using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;

public class SellerRequestConfiguration : IEntityTypeConfiguration<SellerRequest>
{
    public void Configure(EntityTypeBuilder<SellerRequest> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.AdditionalInformation)
            .HasMaxLength(500);

        builder.Property(s => s.RejectionReason)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired();

        builder.HasOne(s => s.Company)
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .IsRequired();
    }
}
