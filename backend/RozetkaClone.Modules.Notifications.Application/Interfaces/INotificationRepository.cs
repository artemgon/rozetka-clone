using RozetkaClone.Modules.Notifications.Domain.Entities;
using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Application.Interfaces;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Notification>> GetByUserIdAsync(Guid userId, bool onlyUnread = false, CancellationToken ct = default);
    Task<List<Notification>> GetAllAsync(NotificationChannel? channel = null, NotificationStatus? status = null, CancellationToken ct = default);
    Task AddAsync(Notification notification, CancellationToken ct = default);
    void Delete(Notification notification);
    Task SaveChangesAsync(CancellationToken ct = default);
}