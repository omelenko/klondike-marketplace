using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class ChatConfiguration : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.SellerId)
            .IsRequired();

        builder.HasOne(c => c.Seller)
            .WithMany(/*c => c.Chat*/)
            .HasForeignKey(c => c.SellerId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.Property(c => c.BuyerId)
            .IsRequired();

        builder.HasOne(c => c.Buyer)
            .WithMany(/*c => c.Chat*/)
            .HasForeignKey(c => c.BuyerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Chat)
            .HasForeignKey(m => m.ChatId)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Messages_Chats_ChatId1");

        //builder.Property(c => c.CompanyId)
        //    .IsRequired(false);

        //builder.HasOne(c => c.Company)
        //    .WithMany(/*c => c.Chat*/)
        //    .HasForeignKey(c => c.CompanyId)
        //    .OnDelete(DeleteBehavior.SetNull)
        //    .IsRequired(false);

        builder.Property(c => c.CreatedAt)
            .IsRequired();
    }
}