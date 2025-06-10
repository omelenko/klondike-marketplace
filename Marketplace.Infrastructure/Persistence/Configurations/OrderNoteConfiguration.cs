using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;

public class OrderNoteConfiguration : IEntityTypeConfiguration<OrderNote>
{
    public void Configure(EntityTypeBuilder<OrderNote> builder)
    {
        builder.HasKey(on => on.Id);

        builder.Property(on => on.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(on => on.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(on => on.CreatedAt)
            .IsRequired();

        builder.HasOne(on => on.Order)
            .WithMany()
            .HasForeignKey(on => on.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(on => on.OrderId);
        builder.HasIndex(on => on.CreatedAt);
    }
}
