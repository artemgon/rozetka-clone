using RozetkaClone.Modules.Notifications.Application.DTOs;
using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Application.Services;

public interface INotificationService
{
    Task<NotificationDto> SendAsync(SendNotificationRequest request, CancellationToken ct = default);
    Task<NotificationDto?> GetByIdAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<List<NotificationDto>> GetMyNotificationsAsync(Guid userId, bool onlyUnread = false, CancellationToken ct = default);
    Task<List<NotificationDto>> GetAllAsync(NotificationChannel? channel = null, NotificationStatus? status = null, CancellationToken ct = default);
    Task<NotificationDto?> MarkAsReadAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default);
}