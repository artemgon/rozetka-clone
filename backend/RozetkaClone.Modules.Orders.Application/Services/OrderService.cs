using RozetkaClone.Modules.Orders.Application.DTOs;
using RozetkaClone.Modules.Orders.Application.Interfaces;
using RozetkaClone.Modules.Orders.Domain.Entities;
using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Application.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken ct = default)
    {
        var items = request.Items.Select(i => (i.ProductId, i.ProductName, i.PriceAtPurchase, i.Quantity));
        var order = new Order(userId, request.PaymentMethod, request.DeliveryMethod, request.DeliveryAddress, items);

        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId, Guid userId, bool isAdmin, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(orderId, ct);
        if (order is null) return null;
        if (!isAdmin && order.UserId != userId) return null;

        return MapToDto(order);
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default)
    {
        var orders = await repository.GetUserOrdersAsync(userId, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync(OrderStatus? status = null, CancellationToken ct = default)
    {
        var orders = await repository.GetAllOrdersAsync(status, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto?> ChangeOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(orderId, ct);
        if (order is null) return null;

        order.ChangeStatus(newStatus);
        await repository.SaveChangesAsync(ct);

        return MapToDto(order);
    }

    public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId, bool isAdmin, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(orderId, ct);
        if (order is null) return false;
        if (!isAdmin && order.UserId != userId) return false;

        order.Cancel();
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static OrderDto MapToDto(Order order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.UserId,
            order.Status,
            order.PaymentStatus,
            order.PaymentMethod,
            order.DeliveryMethod,
            order.DeliveryAddress,
            order.TotalAmount,
            order.CreatedAtUtc,
            order.Items.Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.ProductName,
                i.PriceAtPurchase,
                i.Quantity,
                i.PriceAtPurchase * i.Quantity)).ToList()
        );
}