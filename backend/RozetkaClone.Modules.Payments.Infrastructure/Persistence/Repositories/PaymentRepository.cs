using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Payments.Application.Interfaces;
using RozetkaClone.Modules.Payments.Domain.Entities;

namespace RozetkaClone.Modules.Payments.Infrastructure.Persistence.Repositories;

public class PaymentRepository(PaymentsDbContext dbContext) : IPaymentRepository
{
    public Task<Payment?> GetByIdAsync(Guid paymentId, CancellationToken ct = default) =>
        dbContext.Payments
            .Include(p => p.Transactions)
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct);

    public Task<List<Payment>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default) =>
        dbContext.Payments
            .Include(p => p.Transactions)
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(ct);

    public Task AddAsync(Payment payment, CancellationToken ct = default) =>
        dbContext.Payments.AddAsync(payment, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}