using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Slug)
            .HasConversion(s => s.Value, s => new Slug(s))
            .HasMaxLength(Slug.MaxLength)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.Property(c => c.Image)
            .HasConversion(
                i => i != null ? i.Value : null,
                i => i != null ? new Url(i) : null)
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(c => c.ContactEmail)
            .HasConversion(e => e.Value, e => new Email(e))
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.ContactPhone)
            .HasConversion(p => p.Value, p => new Phone(p))
            .HasMaxLength(13) // +380XXYYYYYYY
            .IsRequired();

        // TODO: подумайте, чи треба обовязково всі поля, чи лише частину.
        builder.OwnsOne(c => c.Address, a =>
        {
            a.Property(ad => ad.Region)
                .HasColumnName("AddressRegion")
                .HasMaxLength(AddressVO.MaxLength)
                .IsRequired();

            a.Property(ad => ad.City)
                .HasColumnName("AddressCity")
                .HasMaxLength(AddressVO.MaxLength)
                .IsRequired();

            a.Property(ad => ad.Street)
                .HasColumnName("AddressStreet")
                .HasMaxLength(AddressVO.MaxLengthStreet)
                .IsRequired();

            a.Property(ad => ad.PostalCode)
                .HasColumnName("AddressPostalCode")
                .HasMaxLength(AddressVO.MaxLengthPostalCode)
                .IsRequired();
        });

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
                    .HasMaxLength(255)
                    .IsRequired(false);
            });
        });

        builder.Property(c => c.ApprovedByUserId)
            .IsRequired(false);

        builder.HasOne(c => c.ApprovedByUser)
            .WithMany()
            .HasForeignKey(c => c.ApprovedByUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Company_AspNetUsers_ApprovedByUserId");

    }
}