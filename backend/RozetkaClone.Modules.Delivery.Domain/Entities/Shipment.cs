using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Domain.Entities;

public class Shipment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public DeliveryProvider Provider { get; private set; }
    public DeliveryStatus Status { get; private set; }
    public string TrackingNumber { get; private set; } = string.Empty;
    public string RecipientName { get; private set; } = string.Empty;
    public string RecipientPhone { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string AddressOrBranch { get; private set; } = string.Empty;
    public decimal ShippingCost { get; private set; }
    public DateTime? EstimatedDeliveryUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private Shipment() { }

    public Shipment(
        Guid orderId,
        Guid userId,
        DeliveryProvider provider,
        string recipientName,
        string recipientPhone,
        string city,
        string addressOrBranch,
        decimal shippingCost,
        DateTime? estimatedDeliveryUtc = null)
    {
        if (shippingCost < 0)
            throw new ArgumentException("Shipping cost cannot be negative.", nameof(shippingCost));

        Id = Guid.NewGuid();
        OrderId = orderId;
        UserId = userId;
        Provider = provider;
        Status = DeliveryStatus.Created;
        TrackingNumber = GenerateTrackingNumber(provider);
        RecipientName = recipientName;
        RecipientPhone = recipientPhone;
        City = city;
        AddressOrBranch = addressOrBranch;
        ShippingCost = shippingCost;
        EstimatedDeliveryUtc = estimatedDeliveryUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateStatus(DeliveryStatus newStatus, string? trackingNumber = null)
    {
        Status = newStatus;
        if (!string.IsNullOrWhiteSpace(trackingNumber))
            TrackingNumber = trackingNumber.Trim();

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAddress(string city, string addressOrBranch)
    {
        if (Status is DeliveryStatus.Shipped or DeliveryStatus.InTransit or DeliveryStatus.Delivered)
            throw new InvalidOperationException("Cannot change address after shipment has been shipped.");

        City = city;
        AddressOrBranch = addressOrBranch;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == DeliveryStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel a delivered shipment.");

        Status = DeliveryStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string GenerateTrackingNumber(DeliveryProvider provider)
    {
        var prefix = provider switch
        {
            DeliveryProvider.NovaPoshta => "NP",
            DeliveryProvider.UkrPoshta => "UP",
            DeliveryProvider.Meest => "MS",
            DeliveryProvider.Courier => "CR",
            DeliveryProvider.Pickup => "PK",
            _ => "DL"
        };

        return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
    }
}