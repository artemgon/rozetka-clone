using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Cart.Domain.Entities;

public class CartItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}