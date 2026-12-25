using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Modules.Orders.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public OrderPaymentStatus PaymentStatus { get; private set; }
    public string PaymentMethod { get; private set; } = string.Empty;
    public string DeliveryMethod { get; private set; } = string.Empty;
    public string DeliveryAddress { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(
        Guid userId,
        string paymentMethod,
        string deliveryMethod,
        string deliveryAddress,
        IEnumerable<(Guid ProductId, string ProductName, decimal PriceAtPurchase, int Quantity)> items)
    {
        Id = Guid.NewGuid();
        OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Id.ToString()[..6].ToUpper()}";
        UserId = userId;
        Status = OrderStatus.New;
        PaymentStatus = OrderPaymentStatus.Pending;
        PaymentMethod = paymentMethod;
        DeliveryMethod = deliveryMethod;
        DeliveryAddress = deliveryAddress;
        CreatedAtUtc = DateTime.UtcNow;

        foreach (var item in items)
        {
            _items.Add(new OrderItem(Id, item.ProductId, item.ProductName, item.PriceAtPurchase, item.Quantity));
        }

        TotalAmount = _items.Sum(i => i.PriceAtPurchase * i.Quantity);
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed order.");

        Status = OrderStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}