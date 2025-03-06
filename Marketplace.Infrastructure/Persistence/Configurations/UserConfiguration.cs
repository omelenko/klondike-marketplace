using Microsoft.EntityFrameworkCore;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;


namespace Marketplace.Infrastructure.Persistence.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasConversion(e => e.Value, a => new EmailVO(a))
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.Password)
            .HasConversion(p => p.Value, a => new PasswordVO(a))
            .IsRequired();

        builder.Property(u => u.Birthday)
            .IsRequired(false);

        builder.Property(u => u.Role)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(u => u.IsApproved)
            .HasDefaultValue(false);

        builder.Property(u => u.ApprovedAt)
            .IsRequired(false);

        builder.Property(u => u.ApprovedByUserId)
            .IsRequired(false);

        builder.HasOne(u => u.ApprovedByUser)
            .WithMany()
            .HasForeignKey(u => u.ApprovedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
