using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Orders.Application.DTOs;
using RozetkaClone.Modules.Orders.Application.Services;
using RozetkaClone.Modules.Orders.Domain.Enums;

namespace RozetkaClone.Api.Controllers.Orders;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsStaff =>
        User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Operator");

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct) =>
        Ok(await orderService.CreateOrderAsync(CurrentUserId, request, ct));

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders(CancellationToken ct) =>
        Ok(await orderService.GetUserOrdersAsync(CurrentUserId, ct));

    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrderById(Guid orderId, CancellationToken ct)
    {
        var order = await orderService.GetOrderByIdAsync(orderId, CurrentUserId, IsStaff, ct);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,Operator")]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderStatus? status, CancellationToken ct) =>
        Ok(await orderService.GetAllOrdersAsync(status, ct));

    [HttpPatch("{orderId:guid}/status")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,Operator")]
    public async Task<IActionResult> ChangeStatus(Guid orderId, [FromBody] ChangeOrderStatusRequest request, CancellationToken ct)
    {
        var result = await orderService.ChangeOrderStatusAsync(orderId, request.Status, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{orderId:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId, CancellationToken ct)
    {
        var cancelled = await orderService.CancelOrderAsync(orderId, CurrentUserId, IsStaff, ct);
        return cancelled ? NoContent() : NotFound();
    }
}