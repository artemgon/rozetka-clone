using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Application.DTOs;

public record ShipmentDto(
    Guid Id,
    Guid OrderId,
    Guid UserId,
    DeliveryProvider Provider,
    DeliveryStatus Status,
    string TrackingNumber,
    string RecipientName,
    string RecipientPhone,
    string City,
    string AddressOrBranch,
    decimal ShippingCost,
    DateTime? EstimatedDeliveryUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public record CreateShipmentRequest(
    Guid OrderId,
    DeliveryProvider Provider,
    string RecipientName,
    string RecipientPhone,
    string City,
    string AddressOrBranch,
    decimal ShippingCost,
    DateTime? EstimatedDeliveryUtc = null);

public record UpdateShipmentStatusRequest(
    DeliveryStatus Status,
    string? TrackingNumber = null);

public record UpdateShipmentAddressRequest(
    string City,
    string AddressOrBranch);