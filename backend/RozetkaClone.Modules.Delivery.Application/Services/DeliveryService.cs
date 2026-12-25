using RozetkaClone.Modules.Delivery.Application.DTOs;
using RozetkaClone.Modules.Delivery.Application.Interfaces;
using RozetkaClone.Modules.Delivery.Domain.Entities;
using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Application.Services;

public class DeliveryService(IShipmentRepository repository) : IDeliveryService
{
    public async Task<ShipmentDto> CreateShipmentAsync(Guid userId, CreateShipmentRequest request, CancellationToken ct = default)
    {
        var shipment = new Shipment(
            request.OrderId,
            userId,
            request.Provider,
            request.RecipientName,
            request.RecipientPhone,
            request.City,
            request.AddressOrBranch,
            request.ShippingCost,
            request.EstimatedDeliveryUtc);

        await repository.AddAsync(shipment, ct);
        await repository.SaveChangesAsync(ct);

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto?> GetByIdAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var shipment = await repository.GetByIdAsync(id, ct);
        if (shipment is null) return null;
        if (!isStaff && shipment.UserId != userId) return null;

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto?> GetByOrderIdAsync(Guid orderId, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var shipment = await repository.GetByOrderIdAsync(orderId, ct);
        if (shipment is null) return null;
        if (!isStaff && shipment.UserId != userId) return null;

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto?> TrackByNumberAsync(string trackingNumber, CancellationToken ct = default)
    {
        var shipment = await repository.GetByTrackingNumberAsync(trackingNumber, ct);
        return shipment is null ? null : MapToDto(shipment);
    }

    public async Task<List<ShipmentDto>> GetAllAsync(DeliveryStatus? status = null, DeliveryProvider? provider = null, CancellationToken ct = default)
    {
        var items = await repository.GetAllAsync(status, provider, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<ShipmentDto?> UpdateStatusAsync(Guid id, UpdateShipmentStatusRequest request, CancellationToken ct = default)
    {
        var shipment = await repository.GetByIdAsync(id, ct);
        if (shipment is null) return null;

        shipment.UpdateStatus(request.Status, request.TrackingNumber);
        await repository.SaveChangesAsync(ct);

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto?> UpdateAddressAsync(Guid id, Guid userId, bool isStaff, UpdateShipmentAddressRequest request, CancellationToken ct = default)
    {
        var shipment = await repository.GetByIdAsync(id, ct);
        if (shipment is null) return null;
        if (!isStaff && shipment.UserId != userId) return null;

        shipment.UpdateAddress(request.City, request.AddressOrBranch);
        await repository.SaveChangesAsync(ct);

        return MapToDto(shipment);
    }

    public async Task<ShipmentDto?> CancelShipmentAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var shipment = await repository.GetByIdAsync(id, ct);
        if (shipment is null) return null;
        if (!isStaff && shipment.UserId != userId) return null;

        shipment.Cancel();
        await repository.SaveChangesAsync(ct);

        return MapToDto(shipment);
    }

    private static ShipmentDto MapToDto(Shipment s) =>
        new(
            s.Id,
            s.OrderId,
            s.UserId,
            s.Provider,
            s.Status,
            s.TrackingNumber,
            s.RecipientName,
            s.RecipientPhone,
            s.City,
            s.AddressOrBranch,
            s.ShippingCost,
            s.EstimatedDeliveryUtc,
            s.CreatedAtUtc,
            s.UpdatedAtUtc);
}