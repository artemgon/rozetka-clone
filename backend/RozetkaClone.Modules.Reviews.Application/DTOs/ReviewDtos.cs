using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Application.DTOs;

public record ReviewDto(
    Guid Id,
    Guid ProductId,
    Guid UserId,
    string AuthorName,
    int Rating,
    string Comment,
    ReviewStatus Status,
    string? StoreReply,
    DateTime? RepliedAtUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public record CreateReviewRequest(
    Guid ProductId,
    string AuthorName,
    int Rating,
    string Comment);

public record UpdateReviewRequest(
    int Rating,
    string Comment);

public record ChangeReviewStatusRequest(ReviewStatus Status);

public record ReplyToReviewRequest(string ReplyText);