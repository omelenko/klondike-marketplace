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
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Slug)
            .HasConversion(s => s.Value, a => new SlugVO(a))
            .HasMaxLength(SlugVO.MaxLength)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(c => c.Image)
            .HasConversion(i => i.Value, a => new UrlVO(a))
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(c => c.ParentId)
            .IsRequired(false);

        builder.HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasMany(c => c.Children)
            .WithOne(c => c.Parent)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false);

        builder.OwnsOne(c => c.Meta, m =>
        {
            m.Property(mt => mt.Title)
                .HasColumnName("MetaTitle")
                .HasMaxLength(100)
                .IsRequired();

            m.Property(mt => mt.Description)
                .HasColumnName("MetaDescription")
                .HasMaxLength(500)
                .IsRequired();

            m.OwnsOne(mt => mt.Image, mi =>
            {
                mi.Property(i => i.Value)
                    .HasColumnName("MetaImage")
                    .HasMaxLength(255);
            });
        });
    }
}
