using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(m => m.Id);

        /*builder.Property(m => m.Id)
            .ValueGeneratedNever();*/
        builder.Property(c => c.ChatId)
            .IsRequired();

        builder.HasOne(m => m.Chat)
            .WithMany(/*c => c.Messages*/)
            .HasForeignKey(m => m.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.SenderId)
            .IsRequired();

        builder.HasOne(m => m.Sender)
            .WithMany(/*u => u.Messages*/)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.MessageText)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.IsRead)
            .HasDefaultValue(false);

        builder.Property(m => m.CreatedAt)
            .IsRequired();
    }
}
