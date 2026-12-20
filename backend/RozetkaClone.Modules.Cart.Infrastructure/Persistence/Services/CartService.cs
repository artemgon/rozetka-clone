using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Cart.Application.DTOs;
using RozetkaClone.Modules.Cart.Application.Interfaces;
using CartEntity = RozetkaClone.Modules.Cart.Domain.Entities.Cart;

namespace RozetkaClone.Modules.Cart.Infrastructure.Services;

public class CartService(ICartRepository cartRepository) : ICartService
{
    public async Task<CartResponse> GetCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await GetOrCreateCartAsync(userId, ct);
        return MapToResponse(cart);
    }

    public async Task<CartResponse> AddItemAsync(Guid userId, AddToCartRequest request, CancellationToken ct = default)
    {
        if (request.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Quantity), "Quantity must be greater than zero.");

        var cart = await GetOrCreateCartAsync(userId, ct);

        // TODO: підтягнути актуальну ціну з модуля Catalog через IProductCatalogService
        decimal unitPrice = 0m;

        cart.AddOrUpdateItem(request.ProductId, request.Quantity, unitPrice);
        await cartRepository.SaveChangesAsync(ct);

        return MapToResponse(cart);
    }

    public async Task<CartResponse> UpdateItemAsync(Guid userId, Guid productId, UpdateCartItemRequest request, CancellationToken ct = default)
    {
        var cart = await GetOrCreateCartAsync(userId, ct);
        cart.UpdateQuantity(productId, request.Quantity);
        await cartRepository.SaveChangesAsync(ct);

        return MapToResponse(cart);
    }

    public async Task<CartResponse> RemoveItemAsync(Guid userId, Guid productId, CancellationToken ct = default)
    {
        var cart = await GetOrCreateCartAsync(userId, ct);
        cart.RemoveItem(productId);
        await cartRepository.SaveChangesAsync(ct);

        return MapToResponse(cart);
    }

    public async Task ClearCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await GetOrCreateCartAsync(userId, ct);
        cart.Clear();
        await cartRepository.SaveChangesAsync(ct);
    }

    private async Task<CartEntity> GetOrCreateCartAsync(Guid userId, CancellationToken ct)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId, ct);
        if (cart is null)
        {
            cart = new CartEntity { UserId = userId };
            await cartRepository.AddAsync(cart, ct);
            await cartRepository.SaveChangesAsync(ct);
        }

        return cart;
    }

    private static CartResponse MapToResponse(CartEntity cart)
    {
        var items = cart.Items
            .Select(i => new CartItemResponse(
                i.ProductId,
                i.Quantity,
                i.UnitPrice,
                i.UnitPrice * i.Quantity))
            .ToList();

        return new CartResponse(
            cart.Id,
            items,
            items.Sum(i => i.Quantity),
            items.Sum(i => i.LineTotal)
        );
    }
}
