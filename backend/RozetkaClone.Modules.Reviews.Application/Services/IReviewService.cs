using RozetkaClone.Modules.Reviews.Application.DTOs;
using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Application.Services;

public interface IReviewService
{
    Task<ReviewDto> CreateReviewAsync(Guid userId, CreateReviewRequest request, CancellationToken ct = default);
    Task<ReviewDto?> GetByIdAsync(Guid reviewId, CancellationToken ct = default);
    Task<List<ReviewDto>> GetProductReviewsAsync(Guid productId, CancellationToken ct = default);
    Task<List<ReviewDto>> GetForModerationAsync(ReviewStatus? status = null, int? rating = null, Guid? productId = null, CancellationToken ct = default);
    Task<ReviewDto?> UpdateReviewAsync(Guid reviewId, Guid userId, bool isStaff, UpdateReviewRequest request, CancellationToken ct = default);
    Task<ReviewDto?> ChangeStatusAsync(Guid reviewId, ReviewStatus newStatus, CancellationToken ct = default);
    Task<ReviewDto?> ReplyAsync(Guid reviewId, string replyText, CancellationToken ct = default);
    Task<bool> DeleteReviewAsync(Guid reviewId, Guid userId, bool isStaff, CancellationToken ct = default);
}