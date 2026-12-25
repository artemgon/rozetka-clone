using RozetkaClone.Modules.Payments.Domain.Enums;

namespace RozetkaClone.Modules.Payments.Application.DTOs;

public record PaymentTransactionDto(
    Guid Id,
    string ExternalTransactionId,
    string Message,
    decimal Amount,
    bool IsSuccess,
    DateTime CreatedAtUtc);

public record PaymentDto(
    Guid Id,
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Currency,
    PaymentProviderType Provider,
    PaymentStatus Status,
    string? ExternalPaymentId,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<PaymentTransactionDto> Transactions);

public record CreatePaymentRequest(
    Guid OrderId,
    decimal Amount,
    PaymentProviderType Provider,
    string Currency = "UAH");

public record ConfirmPaymentRequest(string ExternalTransactionId);