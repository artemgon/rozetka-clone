using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Application.DTOs;

public record PromotionDto(
    Guid Id,
    string Title,
    string Description,
    string? BannerImageUrl,
    PromotionType Type,
    decimal DiscountValue,
    PromotionStatus Status,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime CreatedAtUtc);

public record CreatePromotionRequest(
    string Title,
    string Description,
    PromotionType Type,
    decimal DiscountValue,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string? BannerImageUrl = null);

public record UpdatePromotionRequest(
    string Title,
    string Description,
    PromotionType Type,
    decimal DiscountValue,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string? BannerImageUrl = null);

public record ChangePromotionStatusRequest(PromotionStatus Status);

public record PromoCodeDto(
    Guid Id,
    string Code,
    PromotionType DiscountType,
    decimal DiscountValue,
    decimal? MinOrderAmount,
    int? UsageLimit,
    int UsedCount,
    bool IsActive,
    DateTime ExpiresAtUtc);

public record CreatePromoCodeRequest(
    string Code,
    PromotionType DiscountType,
    decimal DiscountValue,
    DateTime ExpiresAtUtc,
    decimal? MinOrderAmount = null,
    int? UsageLimit = null);

public record ValidatePromoCodeRequest(string Code, decimal OrderAmount);

public record PromoCodeValidationResult(
    bool IsValid,
    string Code,
    decimal DiscountAmount,
    decimal FinalAmount,
    string? Error);