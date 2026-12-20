using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Cart.Application.DTOs;

namespace RozetkaClone.Modules.Cart.Application.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetCartAsync(Guid userId, CancellationToken ct = default);
    Task<CartResponse> AddItemAsync(Guid userId, AddToCartRequest request, CancellationToken ct = default);
    Task<CartResponse> UpdateItemAsync(Guid userId, Guid productId, UpdateCartItemRequest request, CancellationToken ct = default);
    Task<CartResponse> RemoveItemAsync(Guid userId, Guid productId, CancellationToken ct = default);
    Task ClearCartAsync(Guid userId, CancellationToken ct = default);
}
