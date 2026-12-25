using RozetkaClone.Modules.Payments.Domain.Enums;

namespace RozetkaClone.Modules.Payments.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "UAH";
    public PaymentProviderType Provider { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? ExternalPaymentId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private readonly List<PaymentTransaction> _transactions = new();
    public IReadOnlyCollection<PaymentTransaction> Transactions => _transactions.AsReadOnly();

    private Payment() { }

    public Payment(Guid orderId, Guid userId, decimal amount, PaymentProviderType provider, string currency = "UAH")
    {
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.", nameof(amount));

        Id = Guid.NewGuid();
        OrderId = orderId;
        UserId = userId;
        Amount = amount;
        Currency = currency;
        Provider = provider;
        Status = PaymentStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkSucceeded(string externalTransactionId)
    {
        Status = PaymentStatus.Succeeded;
        ExternalPaymentId = externalTransactionId;
        UpdatedAtUtc = DateTime.UtcNow;
        _transactions.Add(new PaymentTransaction(Id, externalTransactionId, "PaymentSucceeded", Amount, true));
    }

    public void MarkFailed(string externalTransactionId, string? errorMessage = null)
    {
        Status = PaymentStatus.Failed;
        UpdatedAtUtc = DateTime.UtcNow;
        _transactions.Add(new PaymentTransaction(Id, externalTransactionId, errorMessage ?? "PaymentFailed", Amount, false));
    }

    public void Cancel()
    {
        if (Status == PaymentStatus.Succeeded)
            throw new InvalidOperationException("Cannot cancel a succeeded payment. Use refund instead.");

        Status = PaymentStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Succeeded)
            throw new InvalidOperationException("Only succeeded payments can be refunded.");

        Status = PaymentStatus.Refunded;
        UpdatedAtUtc = DateTime.UtcNow;
        _transactions.Add(new PaymentTransaction(Id, $"REF-{Guid.NewGuid().ToString()[..8].ToUpper()}", "Refunded", Amount, true));
    }
}