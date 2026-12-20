using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Cart.Domain.Entities;

public class Cart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public void AddOrUpdateItem(Guid productId, int quantity, decimal unitPrice)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            existingItem.Quantity += quantity;
            existingItem.UnitPrice = unitPrice;
        }
        else
        {
            Items.Add(new CartItem
            {
                CartId = Id,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice
            });
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateQuantity(Guid productId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return;

        if (quantity <= 0)
            Items.Remove(item);
        else
            item.Quantity = quantity;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveItem(Guid productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return;

        Items.Remove(item);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Clear()
    {
        Items.Clear();
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
