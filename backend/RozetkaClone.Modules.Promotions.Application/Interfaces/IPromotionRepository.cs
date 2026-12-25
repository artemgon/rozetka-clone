using RozetkaClone.Modules.Promotions.Domain.Entities;
using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Application.Interfaces;

public interface IPromotionRepository
{
    Task<Promotion?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Promotion>> GetAllAsync(PromotionStatus? status = null, CancellationToken ct = default);
    Task AddAsync(Promotion promotion, CancellationToken ct = default);
    void Delete(Promotion promotion);
    Task SaveChangesAsync(CancellationToken ct = default);
}