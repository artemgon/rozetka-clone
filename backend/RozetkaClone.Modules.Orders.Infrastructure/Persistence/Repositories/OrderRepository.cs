using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Orders.Application.Interfaces;
using RozetkaClone.Modules.Orders.Domain.Entities;
using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Infrastructure.Persistence.Repositories;

public class OrderRepository(OrdersDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken ct = default) =>
        dbContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

    public Task<List<Order>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default) =>
        dbContext.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<List<Order>> GetAllOrdersAsync(OrderStatus? status = null, CancellationToken ct = default)
    {
        var query = dbContext.Orders.Include(o => o.Items).AsQueryable();
        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return query.OrderByDescending(o => o.CreatedAtUtc).ToListAsync(ct);
    }

    public Task AddAsync(Order order, CancellationToken ct = default) =>
        dbContext.Orders.AddAsync(order, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}