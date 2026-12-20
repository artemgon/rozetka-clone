using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Cart.Application.Interfaces;
using CartEntity = RozetkaClone.Modules.Cart.Domain.Entities.Cart;

namespace RozetkaClone.Modules.Cart.Infrastructure.Persistence.Repositories;

public class CartRepository(CartDbContext dbContext) : ICartRepository
{
    public async Task<CartEntity?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await dbContext.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);
    }

    public async Task AddAsync(CartEntity cart, CancellationToken ct = default)
    {
        await dbContext.Carts.AddAsync(cart, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await dbContext.SaveChangesAsync(ct);
    }
}
