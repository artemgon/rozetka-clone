using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Reviews.Application.Interfaces;
using RozetkaClone.Modules.Reviews.Domain.Entities;
using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Modules.Reviews.Infrastructure.Persistence.Repositories;

public class ReviewRepository(ReviewsDbContext dbContext) : IReviewRepository
{
    public Task<Review?> GetByIdAsync(Guid reviewId, CancellationToken ct = default) =>
        dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct);

    public Task<List<Review>> GetProductReviewsAsync(Guid productId, bool onlyApproved = true, CancellationToken ct = default)
    {
        var query = dbContext.Reviews.Where(r => r.ProductId == productId);
        if (onlyApproved)
            query = query.Where(r => r.Status == ReviewStatus.Approved);

        return query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);
    }

    public Task<List<Review>> GetForModerationAsync(
        ReviewStatus? status = null,
        int? rating = null,
        Guid? productId = null,
        CancellationToken ct = default)
    {
        var query = dbContext.Reviews.AsQueryable();

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);
        if (rating.HasValue)
            query = query.Where(r => r.Rating == rating.Value);
        if (productId.HasValue)
            query = query.Where(r => r.ProductId == productId.Value);

        return query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);
    }

    public Task AddAsync(Review review, CancellationToken ct = default) =>
        dbContext.Reviews.AddAsync(review, ct).AsTask();

    public void Delete(Review review) =>
        dbContext.Reviews.Remove(review);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}