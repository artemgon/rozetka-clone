using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Domain.Entities;

public class Promotion
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? BannerImageUrl { get; private set; }
    public PromotionType Type { get; private set; }
    public decimal DiscountValue { get; private set; }
    public PromotionStatus Status { get; private set; }
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private Promotion() { }

    public Promotion(
        string title,
        string description,
        PromotionType type,
        decimal discountValue,
        DateTime startDateUtc,
        DateTime endDateUtc,
        string? bannerImageUrl = null)
    {
        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be greater than zero.", nameof(discountValue));
        if (type == PromotionType.Percentage && discountValue > 100)
            throw new ArgumentOutOfRangeException(nameof(discountValue), "Percentage discount cannot exceed 100%.");
        if (endDateUtc <= startDateUtc)
            throw new ArgumentException("End date must be after start date.");

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        BannerImageUrl = bannerImageUrl;
        Type = type;
        DiscountValue = discountValue;
        Status = PromotionStatus.Draft;
        StartDateUtc = startDateUtc;
        EndDateUtc = endDateUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string title,
        string description,
        PromotionType type,
        decimal discountValue,
        DateTime startDateUtc,
        DateTime endDateUtc,
        string? bannerImageUrl)
    {
        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be greater than zero.", nameof(discountValue));
        if (type == PromotionType.Percentage && discountValue > 100)
            throw new ArgumentOutOfRangeException(nameof(discountValue), "Percentage discount cannot exceed 100%.");
        if (endDateUtc <= startDateUtc)
            throw new ArgumentException("End date must be after start date.");

        Title = title;
        Description = description;
        Type = type;
        DiscountValue = discountValue;
        StartDateUtc = startDateUtc;
        EndDateUtc = endDateUtc;
        BannerImageUrl = bannerImageUrl;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(PromotionStatus status)
    {
        Status = status;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}