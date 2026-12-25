using RozetkaClone.Modules.Promotions.Application.DTOs;
using RozetkaClone.Modules.Promotions.Application.Interfaces;
using RozetkaClone.Modules.Promotions.Domain.Entities;
using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Application.Services;

public class PromotionService(
    IPromotionRepository promotionRepository,
    IPromoCodeRepository promoCodeRepository) : IPromotionService
{
    public async Task<PromotionDto> CreatePromotionAsync(CreatePromotionRequest request, CancellationToken ct = default)
    {
        var promotion = new Promotion(
            request.Title,
            request.Description,
            request.Type,
            request.DiscountValue,
            request.StartDateUtc,
            request.EndDateUtc,
            request.BannerImageUrl);

        await promotionRepository.AddAsync(promotion, ct);
        await promotionRepository.SaveChangesAsync(ct);

        return MapPromotion(promotion);
    }

    public async Task<PromotionDto?> GetPromotionByIdAsync(Guid id, CancellationToken ct = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(id, ct);
        return promotion is null ? null : MapPromotion(promotion);
    }

    public async Task<List<PromotionDto>> GetPromotionsAsync(PromotionStatus? status = null, CancellationToken ct = default)
    {
        var items = await promotionRepository.GetAllAsync(status, ct);
        return [.. items.Select(MapPromotion)];
    }

    public async Task<PromotionDto?> UpdatePromotionAsync(Guid id, UpdatePromotionRequest request, CancellationToken ct = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(id, ct);
        if (promotion is null) return null;

        promotion.Update(
            request.Title,
            request.Description,
            request.Type,
            request.DiscountValue,
            request.StartDateUtc,
            request.EndDateUtc,
            request.BannerImageUrl);

        await promotionRepository.SaveChangesAsync(ct);
        return MapPromotion(promotion);
    }

    public async Task<PromotionDto?> ChangePromotionStatusAsync(Guid id, PromotionStatus status, CancellationToken ct = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(id, ct);
        if (promotion is null) return null;

        promotion.ChangeStatus(status);
        await promotionRepository.SaveChangesAsync(ct);
        return MapPromotion(promotion);
    }

    public async Task<bool> DeletePromotionAsync(Guid id, CancellationToken ct = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(id, ct);
        if (promotion is null) return false;

        promotionRepository.Delete(promotion);
        await promotionRepository.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PromoCodeDto> CreatePromoCodeAsync(CreatePromoCodeRequest request, CancellationToken ct = default)
    {
        var promoCode = new PromoCode(
            request.Code,
            request.DiscountType,
            request.DiscountValue,
            request.ExpiresAtUtc,
            request.MinOrderAmount,
            request.UsageLimit);

        await promoCodeRepository.AddAsync(promoCode, ct);
        await promoCodeRepository.SaveChangesAsync(ct);

        return MapPromoCode(promoCode);
    }

    public async Task<List<PromoCodeDto>> GetPromoCodesAsync(CancellationToken ct = default)
    {
        var items = await promoCodeRepository.GetAllAsync(ct);
        return [.. items.Select(MapPromoCode)];
    }

    public async Task<PromoCodeValidationResult> ValidatePromoCodeAsync(ValidatePromoCodeRequest request, CancellationToken ct = default)
    {
        var code = await promoCodeRepository.GetByCodeAsync(request.Code, ct);
        if (code is null)
            return new PromoCodeValidationResult(false, request.Code, 0, request.OrderAmount, "Promo code not found.");

        if (!code.CanBeApplied(request.OrderAmount, out var error))
            return new PromoCodeValidationResult(false, code.Code, 0, request.OrderAmount, error);

        var discount = code.CalculateDiscount(request.OrderAmount);
        return new PromoCodeValidationResult(true, code.Code, discount, request.OrderAmount - discount, null);
    }

    public async Task<PromoCodeValidationResult> ApplyPromoCodeAsync(ValidatePromoCodeRequest request, CancellationToken ct = default)
    {
        var code = await promoCodeRepository.GetByCodeAsync(request.Code, ct);
        if (code is null)
            return new PromoCodeValidationResult(false, request.Code, 0, request.OrderAmount, "Promo code not found.");

        if (!code.CanBeApplied(request.OrderAmount, out var error))
            return new PromoCodeValidationResult(false, code.Code, 0, request.OrderAmount, error);

        var discount = code.CalculateDiscount(request.OrderAmount);
        code.IncrementUsage();
        await promoCodeRepository.SaveChangesAsync(ct);

        return new PromoCodeValidationResult(true, code.Code, discount, request.OrderAmount - discount, null);
    }

    private static PromotionDto MapPromotion(Promotion p) =>
        new(p.Id, p.Title, p.Description, p.BannerImageUrl, p.Type, p.DiscountValue, p.Status, p.StartDateUtc, p.EndDateUtc, p.CreatedAtUtc);

    private static PromoCodeDto MapPromoCode(PromoCode c) =>
        new(c.Id, c.Code, c.DiscountType, c.DiscountValue, c.MinOrderAmount, c.UsageLimit, c.UsedCount, c.IsActive, c.ExpiresAtUtc);
}