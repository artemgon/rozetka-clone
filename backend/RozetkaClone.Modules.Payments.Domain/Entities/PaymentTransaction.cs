namespace RozetkaClone.Modules.Payments.Domain.Entities;

public class PaymentTransaction
{
    public Guid Id { get; private set; }
    public Guid PaymentId { get; private set; }
    public string ExternalTransactionId { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public bool IsSuccess { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Payment Payment { get; private set; } = null!;

    private PaymentTransaction() { }

    public PaymentTransaction(Guid paymentId, string externalTransactionId, string message, decimal amount, bool isSuccess)
    {
        Id = Guid.NewGuid();
        PaymentId = paymentId;
        ExternalTransactionId = externalTransactionId;
        Message = message;
        Amount = amount;
        IsSuccess = isSuccess;
        CreatedAtUtc = DateTime.UtcNow;
    }
}