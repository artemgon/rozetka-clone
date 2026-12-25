using RozetkaClone.Modules.Payments.Application.DTOs;

namespace RozetkaClone.Modules.Payments.Application.Services;

public interface IPaymentService
{
    Task<PaymentDto> CreatePaymentAsync(Guid userId, CreatePaymentRequest request, CancellationToken ct = default);
    Task<PaymentDto?> GetByIdAsync(Guid paymentId, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<List<PaymentDto>> GetOrderPaymentsAsync(Guid orderId, CancellationToken ct = default);
    Task<PaymentDto?> ConfirmSandboxPaymentAsync(Guid paymentId, string externalTransactionId, CancellationToken ct = default);
    Task<PaymentDto?> CancelPaymentAsync(Guid paymentId, Guid userId, bool isStaff, CancellationToken ct = default);
    Task<PaymentDto?> RefundPaymentAsync(Guid paymentId, CancellationToken ct = default);
}