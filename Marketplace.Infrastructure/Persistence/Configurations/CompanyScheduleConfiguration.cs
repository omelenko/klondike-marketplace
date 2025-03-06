using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class CompanyScheduleConfiguration : IEntityTypeConfiguration<CompanySchedule>
{
    public void Configure(EntityTypeBuilder<CompanySchedule> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CompanyId)
            .IsRequired();

        builder.HasOne(c => c.Company)
            .WithMany(/*c => c.Schedules*/)
            .HasForeignKey(c => c.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.OpenTime)
            .IsRequired();

        builder.Property(c => c.CloseTime)
            .IsRequired();

        builder.Property(c => c.Day)
            .HasConversion<string>()
            .IsRequired();
    }
}
