using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasConversion(e => e.Value, a => new Email(a))
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.Password)
            .HasConversion(p => p.Value, a => new Password(a))
            .IsRequired();

        builder.Property(u => u.Birthday)
            .IsRequired(false);

        builder.Property(u => u.Role)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(u => u.Phone)
            .HasConversion(p => p != null ? p.Value : null, p => p != null ? new Phone(p) : null)
            .HasMaxLength(13) // +380XXYYYYYYY
            .IsRequired(false);

        builder.Property(u => u.Gender)
            .HasConversion<string>()
            .IsRequired(false);

        builder.Property(u => u.Language)
            .HasConversion<string>()
            .IsRequired(false);

        builder.Property(u => u.FirstName)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(u => u.LastName)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(u => u.EmailConfirmed)
            .HasDefaultValue(false);

        builder.Property(u => u.EmailConfirmedAt)
            .IsRequired(false);

        builder.Property(u => u.EmailConfirmationToken)
            .IsRequired(false);

        builder.Property(u => u.PasswordResetToken)
            .IsRequired(false);

        builder.Property(u => u.LastSeenAt)
            .IsRequired(false);

        builder.Property(u => u.IsApproved)
            .HasDefaultValue(false);

        builder.Property(u => u.ApprovedAt)
            .IsRequired(false);

        builder.Property(u => u.ApprovedByUserId)
            .IsRequired(false);

        builder.HasOne(u => u.ApprovedByUser)
            .WithMany()
            .HasForeignKey(u => u.ApprovedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Конфігурація для CategoryVisits як JSON
        builder.Property(u => u.CategoryVisits)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<Guid, int>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new Dictionary<Guid, int>())
            .HasColumnType("jsonb")
            .HasDefaultValue(new Dictionary<Guid, int>());

        builder.Property(u => u.LastCategoryVisitsReset)
            .IsRequired(false);
    }
}
