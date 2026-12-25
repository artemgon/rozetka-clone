using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Modules.Notifications.Domain.Entities;

public class Notification
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Recipient { get; private set; } = string.Empty; // email, телефон або "in-app"
    public NotificationChannel Channel { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public NotificationStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }

    private Notification() { }

    public Notification(
        Guid userId,
        string recipient,
        NotificationChannel channel,
        string title,
        string message)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty.", nameof(message));

        Id = Guid.NewGuid();
        UserId = userId;
        Recipient = recipient;
        Channel = channel;
        Title = title;
        Message = message;
        Status = NotificationStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkSent()
    {
        Status = NotificationStatus.Sent;
        SentAtUtc = DateTime.UtcNow;
        ErrorMessage = null;
    }

    public void MarkFailed(string errorMessage)
    {
        Status = NotificationStatus.Failed;
        ErrorMessage = errorMessage;
    }

    public void MarkRead()
    {
        Status = NotificationStatus.Read;
        ReadAtUtc = DateTime.UtcNow;
    }
}