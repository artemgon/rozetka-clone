using RozetkaClone.Modules.Reviews.Application.DTOs;
using RozetkaClone.Modules.Reviews.Application.Interfaces;
using RozetkaClone.Modules.Reviews.Domain.Entities;
using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Application.Services;

public class ReviewService(IReviewRepository repository) : IReviewService
{
    public async Task<ReviewDto> CreateReviewAsync(Guid userId, CreateReviewRequest request, CancellationToken ct = default)
    {
        var review = new Review(request.ProductId, userId, request.AuthorName, request.Rating, request.Comment);
        await repository.AddAsync(review, ct);
        await repository.SaveChangesAsync(ct);

        return MapToDto(review);
    }

    public async Task<ReviewDto?> GetByIdAsync(Guid reviewId, CancellationToken ct = default)
    {
        var review = await repository.GetByIdAsync(reviewId, ct);
        return review is null ? null : MapToDto(review);
    }

    public async Task<List<ReviewDto>> GetProductReviewsAsync(Guid productId, CancellationToken ct = default)
    {
        var reviews = await repository.GetProductReviewsAsync(productId, onlyApproved: true, ct);
        return reviews.Select(MapToDto).ToList();
    }

    public async Task<List<ReviewDto>> GetForModerationAsync(
        ReviewStatus? status = null,
        int? rating = null,
        Guid? productId = null,
        CancellationToken ct = default)
    {
        var reviews = await repository.GetForModerationAsync(status, rating, productId, ct);
        return reviews.Select(MapToDto).ToList();
    }

    public async Task<ReviewDto?> UpdateReviewAsync(
        Guid reviewId,
        Guid userId,
        bool isStaff,
        UpdateReviewRequest request,
        CancellationToken ct = default)
    {
        var review = await repository.GetByIdAsync(reviewId, ct);
        if (review is null) return null;
        if (!isStaff && review.UserId != userId) return null;

        review.Update(request.Rating, request.Comment);
        await repository.SaveChangesAsync(ct);

        return MapToDto(review);
    }

    public async Task<ReviewDto?> ChangeStatusAsync(Guid reviewId, ReviewStatus newStatus, CancellationToken ct = default)
    {
        var review = await repository.GetByIdAsync(reviewId, ct);
        if (review is null) return null;

        review.ChangeStatus(newStatus);
        await repository.SaveChangesAsync(ct);

        return MapToDto(review);
    }

    public async Task<ReviewDto?> ReplyAsync(Guid reviewId, string replyText, CancellationToken ct = default)
    {
        var review = await repository.GetByIdAsync(reviewId, ct);
        if (review is null) return null;

        review.Reply(replyText);
        await repository.SaveChangesAsync(ct);

        return MapToDto(review);
    }

    public async Task<bool> DeleteReviewAsync(Guid reviewId, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var review = await repository.GetByIdAsync(reviewId, ct);
        if (review is null) return false;
        if (!isStaff && review.UserId != userId) return false;

        repository.Delete(review);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static ReviewDto MapToDto(Review r) =>
        new(
            r.Id,
            r.ProductId,
            r.UserId,
            r.AuthorName,
            r.Rating,
            r.Comment,
            r.Status,
            r.StoreReply,
            r.RepliedAtUtc,
            r.CreatedAtUtc,
            r.UpdatedAtUtc);
}