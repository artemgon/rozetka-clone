using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Delivery.Application.Interfaces;
using RozetkaClone.Modules.Delivery.Domain.Entities;
using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Modules.Delivery.Infrastructure.Persistence.Repositories;

public class ShipmentRepository(DeliveryDbContext dbContext) : IShipmentRepository
{
    public Task<Shipment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        dbContext.Shipments.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Shipment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default) =>
        dbContext.Shipments.FirstOrDefaultAsync(s => s.OrderId == orderId, ct);

    public Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber, CancellationToken ct = default)
    {
        var normalized = trackingNumber.Trim();
        return dbContext.Shipments.FirstOrDefaultAsync(s => s.TrackingNumber == normalized, ct);
    }

    public Task<List<Shipment>> GetAllAsync(DeliveryStatus? status = null, DeliveryProvider? provider = null, CancellationToken ct = default)
    {
        var query = dbContext.Shipments.AsQueryable();

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);
        if (provider.HasValue)
            query = query.Where(s => s.Provider == provider.Value);

        return query.OrderByDescending(s => s.CreatedAtUtc).ToListAsync(ct);
    }

    public Task AddAsync(Shipment shipment, CancellationToken ct = default) =>
        dbContext.Shipments.AddAsync(shipment, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}