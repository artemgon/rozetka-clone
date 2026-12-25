using RozetkaClone.Modules.Payments.Application.DTOs;
using RozetkaClone.Modules.Payments.Application.Interfaces;
using RozetkaClone.Modules.Payments.Domain.Entities;

namespace RozetkaClone.Modules.Payments.Application.Services;

public class PaymentService(IPaymentRepository repository) : IPaymentService
{
    public async Task<PaymentDto> CreatePaymentAsync(Guid userId, CreatePaymentRequest request, CancellationToken ct = default)
    {
        var payment = new Payment(request.OrderId, userId, request.Amount, request.Provider, request.Currency);
        await repository.AddAsync(payment, ct);
        await repository.SaveChangesAsync(ct);

        return MapToDto(payment);
    }

    public async Task<PaymentDto?> GetByIdAsync(Guid paymentId, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var payment = await repository.GetByIdAsync(paymentId, ct);
        if (payment is null) return null;
        if (!isStaff && payment.UserId != userId) return null;

        return MapToDto(payment);
    }

    public async Task<List<PaymentDto>> GetOrderPaymentsAsync(Guid orderId, CancellationToken ct = default)
    {
        var payments = await repository.GetByOrderIdAsync(orderId, ct);
        return [.. payments.Select(MapToDto)];
    }

    public async Task<PaymentDto?> ConfirmSandboxPaymentAsync(Guid paymentId, string externalTransactionId, CancellationToken ct = default)
    {
        var payment = await repository.GetByIdAsync(paymentId, ct);
        if (payment is null) return null;

        payment.MarkSucceeded(externalTransactionId);
        await repository.SaveChangesAsync(ct);

        return MapToDto(payment);
    }

    public async Task<PaymentDto?> CancelPaymentAsync(Guid paymentId, Guid userId, bool isStaff, CancellationToken ct = default)
    {
        var payment = await repository.GetByIdAsync(paymentId, ct);
        if (payment is null) return null;
        if (!isStaff && payment.UserId != userId) return null;

        payment.Cancel();
        await repository.SaveChangesAsync(ct);

        return MapToDto(payment);
    }

    public async Task<PaymentDto?> RefundPaymentAsync(Guid paymentId, CancellationToken ct = default)
    {
        var payment = await repository.GetByIdAsync(paymentId, ct);
        if (payment is null) return null;

        payment.Refund();
        await repository.SaveChangesAsync(ct);

        return MapToDto(payment);
    }

    private static PaymentDto MapToDto(Payment payment) =>
        new(
            payment.Id,
            payment.OrderId,
            payment.UserId,
            payment.Amount,
            payment.Currency,
            payment.Provider,
            payment.Status,
            payment.ExternalPaymentId,
            payment.CreatedAtUtc,
            [.. payment.Transactions.Select(t => new PaymentTransactionDto(
                t.Id,
                t.ExternalTransactionId,
                t.Message,
                t.Amount,
                t.IsSuccess,
                t.CreatedAtUtc))]
        );
}