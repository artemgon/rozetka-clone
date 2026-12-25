using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Payments.Application.DTOs;
using RozetkaClone.Modules.Payments.Application.Services;

namespace RozetkaClone.Api.Controllers.Payments;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController(IPaymentService paymentService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsStaff =>
        User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Manager");

    [HttpPost]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request, CancellationToken ct) =>
        Ok(await paymentService.CreatePaymentAsync(CurrentUserId, request, ct));

    [HttpGet("{paymentId:guid}")]
    public async Task<IActionResult> GetById(Guid paymentId, CancellationToken ct)
    {
        var result = await paymentService.GetByIdAsync(paymentId, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("order/{orderId:guid}")]
    public async Task<IActionResult> GetOrderPayments(Guid orderId, CancellationToken ct) =>
        Ok(await paymentService.GetOrderPaymentsAsync(orderId, ct));

    [HttpPost("{paymentId:guid}/confirm")]
    public async Task<IActionResult> ConfirmSandboxPayment(Guid paymentId, [FromBody] ConfirmPaymentRequest request, CancellationToken ct)
    {
        var result = await paymentService.ConfirmSandboxPaymentAsync(paymentId, request.ExternalTransactionId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{paymentId:guid}/cancel")]
    public async Task<IActionResult> CancelPayment(Guid paymentId, CancellationToken ct)
    {
        var result = await paymentService.CancelPaymentAsync(paymentId, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{paymentId:guid}/refund")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager")]
    public async Task<IActionResult> RefundPayment(Guid paymentId, CancellationToken ct)
    {
        var result = await paymentService.RefundPaymentAsync(paymentId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}