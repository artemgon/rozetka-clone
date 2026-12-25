using RozetkaClone.Modules.Delivery.Domain.Entities;
using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Application.Interfaces;

public interface IShipmentRepository
{
    Task<Shipment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Shipment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber, CancellationToken ct = default);
    Task<List<Shipment>> GetAllAsync(DeliveryStatus? status = null, DeliveryProvider? provider = null, CancellationToken ct = default);
    Task AddAsync(Shipment shipment, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}