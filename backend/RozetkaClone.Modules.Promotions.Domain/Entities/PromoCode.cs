using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Domain.Entities;

public class PromoCode
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public PromotionType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public decimal? MinOrderAmount { get; private set; }
    public int? UsageLimit { get; private set; }
    public int UsedCount { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private PromoCode() { }

    public PromoCode(
        string code,
        PromotionType discountType,
        decimal discountValue,
        DateTime expiresAtUtc,
        decimal? minOrderAmount = null,
        int? usageLimit = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Promo code cannot be empty.", nameof(code));
        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be greater than zero.", nameof(discountValue));
        if (discountType == PromotionType.Percentage && discountValue > 100)
            throw new ArgumentOutOfRangeException(nameof(discountValue), "Percentage discount cannot exceed 100%.");

        Id = Guid.NewGuid();
        Code = code.Trim().ToUpperInvariant();
        DiscountType = discountType;
        DiscountValue = discountValue;
        MinOrderAmount = minOrderAmount;
        UsageLimit = usageLimit;
        UsedCount = 0;
        IsActive = true;
        ExpiresAtUtc = expiresAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public bool CanBeApplied(decimal orderAmount, out string? error)
    {
        error = null;

        if (!IsActive)
        {
            error = "Promo code is inactive.";
            return false;
        }
        if (DateTime.UtcNow > ExpiresAtUtc)
        {
            error = "Promo code has expired.";
            return false;
        }
        if (UsageLimit.HasValue && UsedCount >= UsageLimit.Value)
        {
            error = "Promo code usage limit has been reached.";
            return false;
        }
        if (MinOrderAmount.HasValue && orderAmount < MinOrderAmount.Value)
        {
            error = $"Minimum order amount is {MinOrderAmount.Value}.";
            return false;
        }

        return true;
    }

    public decimal CalculateDiscount(decimal orderAmount) =>
        DiscountType == PromotionType.Percentage
            ? Math.Round(orderAmount * (DiscountValue / 100m), 2)
            : Math.Min(DiscountValue, orderAmount);

    public void IncrementUsage()
    {
        UsedCount++;
    }

    public void SetActive(bool isActive) => IsActive = isActive;
}