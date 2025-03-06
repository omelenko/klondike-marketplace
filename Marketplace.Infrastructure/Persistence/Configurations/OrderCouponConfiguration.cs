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
public class OrderCouponConfiguration : IEntityTypeConfiguration<OrderCoupon>
{
    public void Configure(EntityTypeBuilder<OrderCoupon> builder)
    {
        builder.HasKey(oc => oc.Id);

        //builder.Property(oc => oc.Id)
        //    .ValueGeneratedNever();

        builder.Property(c => c.OrderId)
            .IsRequired();

        builder.HasOne(oc => oc.Order)
            .WithMany(/*o => o.OrderCoupons*/)
            .HasForeignKey(oc => oc.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.CouponId)
            .IsRequired();

        builder.HasOne(oc => oc.Coupon)
            .WithMany(/*c => c.OrderCoupons*/)
            .HasForeignKey(oc => oc.CouponId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
