using RozetkaClone.Modules.Notifications.Application.DTOs;
using RozetkaClone.Modules.Notifications.Application.Interfaces;
using RozetkaClone.Modules.Notifications.Domain.Entities;
using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Application.Services;

public class NotificationService(INotificationRepository repository) : INotificationService
{
    public async Task<NotificationDto> SendAsync(SendNotificationRequest request, CancellationToken ct = default)
    {
        var notification = new Notification(
            request.UserId,
            request.Recipient,
            request.Channel,
            request.Title,
            request.Message);

        // Заглушка відправки: одразу позначаємо як Sent.
        // Пізніше сюди підключаються реальні провайдери Email (SMTP/SendGrid), SMS або Firebase Push.
        notification.MarkSent();

        await repository.AddAsync(notification, ct);
        await repository.SaveChangesAsync(ct);

        return MapToDto(notification);
    }

    public async Task<NotificationDto?> GetByIdAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var notification = await repository.GetByIdAsync(id, ct);
        if (notification is null) return null;
        if (!isStaff && notification.UserId != userId) return null;

        return MapToDto(notification);
    }

    public async Task<List<NotificationDto>> GetMyNotificationsAsync(Guid userId, bool onlyUnread = false, CancellationToken ct = default)
    {
        var items = await repository.GetByUserIdAsync(userId, onlyUnread, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<List<NotificationDto>> GetAllAsync(
        NotificationChannel? channel = null,
        NotificationStatus? status = null,
        CancellationToken ct = default)
    {
        var items = await repository.GetAllAsync(channel, status, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<NotificationDto?> MarkAsReadAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var notification = await repository.GetByIdAsync(id, ct);
        if (notification is null) return null;
        if (!isStaff && notification.UserId != userId) return null;

        notification.MarkRead();
        await repository.SaveChangesAsync(ct);

        return MapToDto(notification);
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
    {
        var unread = await repository.GetByUserIdAsync(userId, onlyUnread: true, ct);
        foreach (var item in unread)
        {
            item.MarkRead();
        }

        if (unread.Count > 0)
            await repository.SaveChangesAsync(ct);

        return unread.Count;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var notification = await repository.GetByIdAsync(id, ct);
        if (notification is null) return false;
        if (!isStaff && notification.UserId != userId) return false;

        repository.Delete(notification);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static NotificationDto MapToDto(Notification n) =>
        new(
            n.Id,
            n.UserId,
            n.Recipient,
            n.Channel,
            n.Title,
            n.Message,
            n.Status,
            n.ErrorMessage,
            n.CreatedAtUtc,
            n.SentAtUtc,
            n.ReadAtUtc);
}