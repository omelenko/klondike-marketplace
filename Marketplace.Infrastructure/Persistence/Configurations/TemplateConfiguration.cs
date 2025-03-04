using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Configurations;
public class Configuration : IEntityTypeConfiguration<>
{
    public void Configure(EntityTypeBuilder<> builder)
    {
        throw new NotImplementedException();
    }
}
