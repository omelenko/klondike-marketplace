using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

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

        // Конфігурація для CompanyRequestData як JSON
        builder.Property(s => s.CompanyRequestData)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<CompanyRequestData>(v, (JsonSerializerOptions)null))
            .HasColumnType("jsonb")
            .IsRequired();

        // Конфігурація для FinanceRequestData як JSON
        builder.Property(s => s.FinanceRequestData)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<FinanceRequestData>(v, (JsonSerializerOptions)null))
            .HasColumnType("jsonb")
            .IsRequired();

        // Конфігурація для ScheduleRequestData як JSON
        builder.Property(s => s.ScheduleRequestData)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<ScheduleRequestData>(v, (JsonSerializerOptions)null))
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .IsRequired();
    }
}
