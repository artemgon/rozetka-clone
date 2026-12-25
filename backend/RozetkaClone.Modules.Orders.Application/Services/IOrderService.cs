using RozetkaClone.Modules.Orders.Application.DTOs;
using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Application.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderDto?> GetOrderByIdAsync(Guid orderId, Guid userId, bool isAdmin, CancellationToken ct = default);
    Task<List<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default);
    Task<List<OrderDto>> GetAllOrdersAsync(OrderStatus? status = null, CancellationToken ct = default);
    Task<OrderDto?> ChangeOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken ct = default);
    Task<bool> CancelOrderAsync(Guid orderId, Guid userId, bool isAdmin, CancellationToken ct = default);
}
