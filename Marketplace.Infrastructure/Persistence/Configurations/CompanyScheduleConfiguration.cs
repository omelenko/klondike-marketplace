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
        throw new NotImplementedException();
    }
}
