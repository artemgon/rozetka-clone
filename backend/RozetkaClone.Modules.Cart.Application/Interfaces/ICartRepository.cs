using System;
using System.Collections.Generic;
using System.Text;
using CartEntity = RozetkaClone.Modules.Cart.Domain.Entities.Cart;

namespace RozetkaClone.Modules.Cart.Application.Interfaces;

public interface ICartRepository
{
    Task<CartEntity?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(CartEntity cart, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
