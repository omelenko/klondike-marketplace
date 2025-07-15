﻿using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Collections.Generic;
using System.Linq;

namespace Marketplace.Application.Commands.CartItem;

public class StoreCartItemCommandHandler : IRequestHandler<StoreCartItemCommand, Guid>
{
    private readonly ICartItemRepository _cartItemRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public StoreCartItemCommandHandler(
        ICartItemRepository cartItemRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _cartItemRepository = cartItemRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreCartItemCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує товар з таким ID
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new ArgumentException($"Товар з ID {request.ProductId} не знайдено", nameof(request.ProductId));
        }

        // Перевіряємо, чи існує вже такий товар з такими ж атрибутами у кошику
        var existingItems = await _cartItemRepository.GetByCartIdAndProductIdAsync(
            request.CartId,
            request.ProductId,
            cancellationToken);

        // Шукаємо елемент з такими ж атрибутами
        Domain.Entities.CartItem existingItem = null;
        if (existingItems != null)
        {
            // Якщо це список, шукаємо по атрибутах
            if (existingItems is IEnumerable<Domain.Entities.CartItem> itemsList)
            {
                existingItem = itemsList.FirstOrDefault(item =>
                    AreAttributesEqual(item.Attributes, request.Attributes));
            }
            // Якщо це один елемент, перевіряємо атрибути
            else if (existingItems is Domain.Entities.CartItem singleItem)
            {
                if (AreAttributesEqual(singleItem.Attributes, request.Attributes))
                {
                    existingItem = singleItem;
                }
            }
        }

        if (existingItem != null)
        {
            // Якщо товар з такими ж атрибутами вже є в кошику, оновлюємо кількість
            existingItem.Update(existingItem.Quantity + request.Quantity, request.Attributes);
            await _cartItemRepository.UpdateAsync(existingItem, cancellationToken);

            // Оновлюємо дату оновлення кошика
            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart != null)
            {
                cart.Update();
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            return existingItem.Id;
        }
        else
        {
            // Якщо товару з такими атрибутами немає в кошику, додаємо новий
            var cartItem = new Domain.Entities.CartItem(
                request.CartId,
                request.ProductId,
                request.Quantity,
                request.Attributes);

            await _cartItemRepository.AddAsync(cartItem, cancellationToken);

            // Оновлюємо дату оновлення кошика
            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart != null)
            {
                cart.Update();
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            return cartItem.Id;
        }
    }

    /// <summary>
    /// Порівнює два словники атрибутів на рівність
    /// </summary>
    private static bool AreAttributesEqual(Dictionary<string, string> attributes1, Dictionary<string, string> attributes2)
    {
        // Якщо обидва null або порожні
        var isEmpty1 = attributes1 == null || attributes1.Count == 0;
        var isEmpty2 = attributes2 == null || attributes2.Count == 0;

        if (isEmpty1 && isEmpty2) return true;
        if (isEmpty1 || isEmpty2) return false;

        // Порівнюємо кількість елементів
        if (attributes1.Count != attributes2.Count) return false;

        // Порівнюємо кожну пару ключ-значення
        foreach (var kvp in attributes1)
        {
            if (!attributes2.TryGetValue(kvp.Key, out var value2) ||
                !string.Equals(kvp.Value, value2, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}
