using RozetkaClone.Modules.Reviews.Domain.Entities;
using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Application.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(Guid reviewId, CancellationToken ct = default);
    Task<List<Review>> GetProductReviewsAsync(Guid productId, bool onlyApproved = true, CancellationToken ct = default);
    Task<List<Review>> GetForModerationAsync(ReviewStatus? status = null, int? rating = null, Guid? productId = null, CancellationToken ct = default);
    Task AddAsync(Review review, CancellationToken ct = default);
    void Delete(Review review);
    Task SaveChangesAsync(CancellationToken ct = default);
}