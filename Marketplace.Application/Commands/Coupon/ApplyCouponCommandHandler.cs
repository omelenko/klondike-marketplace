﻿using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Commands.Coupon;

public class ApplyCouponCommandHandler : IRequestHandler<ApplyCouponCommand, bool>
{
    private readonly ICouponRepository _couponRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderCouponRepository _orderCouponRepository;

    public ApplyCouponCommandHandler(
        ICouponRepository couponRepository,
        IOrderRepository orderRepository,
        IOrderCouponRepository orderCouponRepository)
    {
        _couponRepository = couponRepository;
        _orderRepository = orderRepository;
        _orderCouponRepository = orderCouponRepository;
    }

    public async Task<bool> Handle(ApplyCouponCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує замовлення
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null)
            throw new InvalidOperationException($"Замовлення з ID {request.OrderId} не знайдено.");

        // Перевіряємо, чи замовлення належить користувачу
        if (order.CustomerId != request.UserId)
            throw new UnauthorizedAccessException("Ви не можете застосувати купон до чужого замовлення.");

        // Знаходимо купон за кодом
        var coupons = await _couponRepository.GetAllAsync(
            filter: c => c.Code == request.CouponCode,
            cancellationToken: cancellationToken
        );
        var coupon = coupons.FirstOrDefault();
        if (coupon == null)
            throw new InvalidOperationException($"Купон з кодом {request.CouponCode} не знайдено.");

        // Перевіряємо, чи купон не прострочений
        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTime.UtcNow)
            throw new InvalidOperationException("Термін дії купона закінчився.");

        // Перевіряємо, чи купон вже не застосований до цього замовлення
        var existingOrderCoupons = await _orderCouponRepository.GetAllAsync(
            filter: oc => oc.OrderId == request.OrderId && oc.CouponId == coupon.Id,
            cancellationToken: cancellationToken
        );
        if (existingOrderCoupons.Any())
            throw new InvalidOperationException("Цей купон вже застосований до цього замовлення.");

        // Створюємо новий OrderCoupon
        var orderCoupon = new Domain.Entities.OrderCoupon(
            request.OrderId,
            coupon.Id
        );

        // Зберігаємо OrderCoupon
        await _orderCouponRepository.AddAsync(orderCoupon, cancellationToken);

        return true;
    }
}
