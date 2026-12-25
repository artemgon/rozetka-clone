using RozetkaClone.Modules.Promotions.Domain.Entities;

namespace RozetkaClone.Modules.Promotions.Application.Interfaces;

public interface IPromoCodeRepository
{
    Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<PromoCode?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<PromoCode>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(PromoCode promoCode, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}