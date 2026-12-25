namespace RozetkaClone.Modules.Delivery.Domain.Enums;

public enum DeliveryStatus
{
    Created = 1,
    Processing = 2,
    Shipped = 3,
    InTransit = 4,
    ArrivedAtBranch = 5,
    Delivered = 6,
    Cancelled = 7
}