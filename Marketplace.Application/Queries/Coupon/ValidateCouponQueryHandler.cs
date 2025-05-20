﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Coupon;

public class ValidateCouponQueryHandler : IRequestHandler<ValidateCouponQuery, CouponValidationResponse>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

    public ValidateCouponQueryHandler(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CouponValidationResponse> Handle(ValidateCouponQuery request, CancellationToken cancellationToken)
    {
        // Знаходимо купон за кодом
        var coupons = await _repository.GetAllAsync(
            filter: c => c.Code == request.Code,
            cancellationToken: cancellationToken
        );
        var coupon = coupons.FirstOrDefault();
        
        if (coupon == null)
            return new CouponValidationResponse(false, "Купон не знайдено.");

        // Перевіряємо, чи купон не прострочений
        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTime.UtcNow)
            return new CouponValidationResponse(false, "Термін дії купона закінчився.");

        // Купон валідний
        var couponResponse = _mapper.Map<CouponResponse>(coupon);
        return new CouponValidationResponse(true, "Купон валідний.", couponResponse);
    }
}
