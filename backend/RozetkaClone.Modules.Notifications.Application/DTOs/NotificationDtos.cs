using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Application.DTOs;

public record NotificationDto(
    Guid Id,
    Guid UserId,
    string Recipient,
    NotificationChannel Channel,
    string Title,
    string Message,
    NotificationStatus Status,
    string? ErrorMessage,
    DateTime CreatedAtUtc,
    DateTime? SentAtUtc,
    DateTime? ReadAtUtc);

public record SendNotificationRequest(
    Guid UserId,
    string Recipient,
    NotificationChannel Channel,
    string Title,
    string Message);