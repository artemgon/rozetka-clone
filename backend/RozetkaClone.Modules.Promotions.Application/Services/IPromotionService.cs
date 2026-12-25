using RozetkaClone.Modules.Promotions.Application.DTOs;
using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Application.Services;

public interface IPromotionService
{
    Task<PromotionDto> CreatePromotionAsync(CreatePromotionRequest request, CancellationToken ct = default);
    Task<PromotionDto?> GetPromotionByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<PromotionDto>> GetPromotionsAsync(PromotionStatus? status = null, CancellationToken ct = default);
    Task<PromotionDto?> UpdatePromotionAsync(Guid id, UpdatePromotionRequest request, CancellationToken ct = default);
    Task<PromotionDto?> ChangePromotionStatusAsync(Guid id, PromotionStatus status, CancellationToken ct = default);
    Task<bool> DeletePromotionAsync(Guid id, CancellationToken ct = default);

    Task<PromoCodeDto> CreatePromoCodeAsync(CreatePromoCodeRequest request, CancellationToken ct = default);
    Task<List<PromoCodeDto>> GetPromoCodesAsync(CancellationToken ct = default);
    Task<PromoCodeValidationResult> ValidatePromoCodeAsync(ValidatePromoCodeRequest request, CancellationToken ct = default);
    Task<PromoCodeValidationResult> ApplyPromoCodeAsync(ValidatePromoCodeRequest request, CancellationToken ct = default);
}