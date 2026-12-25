using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Application.DTOs;

public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal PriceAtPurchase,
    int Quantity,
    decimal TotalPrice);

public record OrderDto(
    Guid Id,
    string OrderNumber,
    Guid UserId,
    OrderStatus Status,
    OrderPaymentStatus PaymentStatus,
    string PaymentMethod,
    string DeliveryMethod,
    string DeliveryAddress,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<OrderItemDto> Items);

public record CreateOrderItemRequest(
    Guid ProductId,
    string ProductName,
    decimal PriceAtPurchase,
    int Quantity);

public record CreateOrderRequest(
    string PaymentMethod,
    string DeliveryMethod,
    string DeliveryAddress,
    List<CreateOrderItemRequest> Items);

public record ChangeOrderStatusRequest(OrderStatus Status);