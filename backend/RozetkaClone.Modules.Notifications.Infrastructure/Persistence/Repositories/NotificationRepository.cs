using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Notifications.Application.Interfaces;
using RozetkaClone.Modules.Notifications.Domain.Entities;
using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Infrastructure.Persistence.Repositories;

public class NotificationRepository(NotificationsDbContext dbContext) : INotificationRepository
{
    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        dbContext.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);

    public Task<List<Notification>> GetByUserIdAsync(Guid userId, bool onlyUnread = false, CancellationToken ct = default)
    {
        var query = dbContext.Notifications.Where(n => n.UserId == userId);
        if (onlyUnread)
            query = query.Where(n => n.Status != NotificationStatus.Read);

        return query.OrderByDescending(n => n.CreatedAtUtc).ToListAsync(ct);
    }

    public Task<List<Notification>> GetAllAsync(
        NotificationChannel? channel = null,
        NotificationStatus? status = null,
        CancellationToken ct = default)
    {
        var query = dbContext.Notifications.AsQueryable();

        if (channel.HasValue)
            query = query.Where(n => n.Channel == channel.Value);
        if (status.HasValue)
            query = query.Where(n => n.Status == status.Value);

        return query.OrderByDescending(n => n.CreatedAtUtc).ToListAsync(ct);
    }

    public Task AddAsync(Notification notification, CancellationToken ct = default) =>
        dbContext.Notifications.AddAsync(notification, ct).AsTask();

    public void Delete(Notification notification) =>
        dbContext.Notifications.Remove(notification);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}