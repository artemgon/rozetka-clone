using RozetkaClone.Modules.Orders.Domain.Entities;
using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken ct = default);
    Task<List<Order>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default);
    Task<List<Order>> GetAllOrdersAsync(OrderStatus? status = null, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}