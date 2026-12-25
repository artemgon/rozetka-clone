using RozetkaClone.Modules.Delivery.Application.DTOs;
using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Application.Services;

public interface IDeliveryService
{
    Task<ShipmentDto> CreateShipmentAsync(Guid userId, CreateShipmentRequest request, CancellationToken ct = default);
    Task<ShipmentDto?> GetByIdAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<ShipmentDto?> GetByOrderIdAsync(Guid orderId, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<ShipmentDto?> TrackByNumberAsync(string trackingNumber, CancellationToken ct = default);
    Task<List<ShipmentDto>> GetAllAsync(DeliveryStatus? status = null, DeliveryProvider? provider = null, CancellationToken ct = default);
    Task<ShipmentDto?> UpdateStatusAsync(Guid id, UpdateShipmentStatusRequest request, CancellationToken ct = default);
    Task<ShipmentDto?> UpdateAddressAsync(Guid id, Guid userId, bool isStaff, UpdateShipmentAddressRequest request, CancellationToken ct = default);
    Task<ShipmentDto?> CancelShipmentAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default);
}