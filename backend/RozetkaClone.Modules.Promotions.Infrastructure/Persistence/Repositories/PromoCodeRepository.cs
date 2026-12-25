using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Promotions.Application.Interfaces;
using RozetkaClone.Modules.Promotions.Domain.Entities;

namespace RozetkaClone.Modules.Promotions.Infrastructure.Persistence.Repositories;

public class PromoCodeRepository(PromotionsDbContext dbContext) : IPromoCodeRepository
{
    public Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return dbContext.PromoCodes.FirstOrDefaultAsync(c => c.Code == normalized, ct);
    }

    public Task<PromoCode?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        dbContext.PromoCodes.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<List<PromoCode>> GetAllAsync(CancellationToken ct = default) =>
        dbContext.PromoCodes.OrderByDescending(c => c.CreatedAtUtc).ToListAsync(ct);

    public Task AddAsync(PromoCode promoCode, CancellationToken ct = default) =>
        dbContext.PromoCodes.AddAsync(promoCode, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}