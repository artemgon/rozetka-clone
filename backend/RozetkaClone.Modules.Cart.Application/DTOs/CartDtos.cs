using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Cart.Application.DTOs;

public record AddToCartRequest(Guid ProductId, int Quantity = 1);

public record UpdateCartItemRequest(int Quantity);

public record CartItemResponse(
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal
);

public record CartResponse(
    Guid Id,
    IReadOnlyCollection<CartItemResponse> Items,
    int TotalItemsCount,
    decimal TotalPrice
);