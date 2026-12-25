using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Domain.Entities;

public class Review
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid UserId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public int Rating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public ReviewStatus Status { get; private set; }
    public string? StoreReply { get; private set; }
    public DateTime? RepliedAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private Review() { }

    public Review(Guid productId, Guid userId, string authorName, int rating, string comment)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

        Id = Guid.NewGuid();
        ProductId = productId;
        UserId = userId;
        AuthorName = authorName;
        Rating = rating;
        Comment = comment;
        Status = ReviewStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(int rating, string comment)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

        Rating = rating;
        Comment = comment;
        Status = ReviewStatus.Pending; // після редагування повертається на модерацію
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(ReviewStatus newStatus)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reply(string replyText)
    {
        if (string.IsNullOrWhiteSpace(replyText))
            throw new ArgumentException("Reply text cannot be empty.", nameof(replyText));

        StoreReply = replyText;
        RepliedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}