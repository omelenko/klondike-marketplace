﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Queries.Cart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartResponse>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IMapper _mapper;

    public GetCartQueryHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _mapper = mapper;
    }

    public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        
        // Якщо кошик не знайдено, повертаємо порожній кошик
        if (cart == null)
        {
            return new CartResponse
            {
                UserId = request.UserId,
                Items = new List<CartItemResponse>(),
                TotalPrice = 0,
                Currency = "UAH" // За замовчуванням використовуємо гривню
            };
        }

        // Отримуємо елементи кошика
        var cartItems = await _cartItemRepository.GetByCartIdAsync(cart.Id, cancellationToken);
        
        // Маппимо кошик
        var cartResponse = _mapper.Map<CartResponse>(cart);
        
        // Маппимо елементи кошика
        var cartItemResponses = _mapper.Map<List<CartItemResponse>>(cartItems);
        cartResponse.Items = cartItemResponses;
        
        // Обчислюємо загальну вартість
        if (cartItemResponses.Any())
        {
            cartResponse.TotalPrice = cartItemResponses.Sum(ci => ci.TotalPrice);
            cartResponse.Currency = cartItemResponses.First().Currency;
        }
        else
        {
            cartResponse.TotalPrice = 0;
            cartResponse.Currency = "UAH"; // За замовчуванням використовуємо гривню
        }
        
        return cartResponse;
    }
}
