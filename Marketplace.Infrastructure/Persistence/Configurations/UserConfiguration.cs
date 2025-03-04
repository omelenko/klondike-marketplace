using Microsoft.EntityFrameworkCore;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;


namespace Marketplace.Infrastructure.Persistence.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.UserName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(e => e.Value, a => new EmailVO(a))
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.Password)
            .HasConversion(p => p.Value, a => new PasswordVO(a))
            .IsRequired();

        //birthday

        builder.Property(c => c.Role)
            .IsRequired();

        //isapproved
        //approvedbyuserid
        //approvedbyuser

            
    }
}
