using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Delivery.Application.DTOs;
using RozetkaClone.Modules.Delivery.Application.Services;
using RozetkaClone.Modules.Delivery.Domain.Enums;

namespace RozetkaClone.Api.Controllers.Delivery;

[ApiController]
[Route("api/delivery")]
public class DeliveryController(IDeliveryService deliveryService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsStaff =>
        User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Manager");

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateShipment([FromBody] CreateShipmentRequest request, CancellationToken ct) =>
        Ok(await deliveryService.CreateShipmentAsync(CurrentUserId, request, ct));

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await deliveryService.GetByIdAsync(id, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("order/{orderId:guid}")]
    [Authorize]
    public async Task<IActionResult> GetByOrderId(Guid orderId, CancellationToken ct)
    {
        var result = await deliveryService.GetByOrderIdAsync(orderId, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("track/{trackingNumber}")]
    [AllowAnonymous]
    public async Task<IActionResult> Track(string trackingNumber, CancellationToken ct)
    {
        var result = await deliveryService.TrackByNumberAsync(trackingNumber, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin,Manager")]
    public async Task<IActionResult> GetAll(
        [FromQuery] DeliveryStatus? status,
        [FromQuery] DeliveryProvider? provider,
        CancellationToken ct) =>
        Ok(await deliveryService.GetAllAsync(status, provider, ct));

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateShipmentStatusRequest request, CancellationToken ct)
    {
        var result = await deliveryService.UpdateStatusAsync(id, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id:guid}/address")]
    [Authorize]
    public async Task<IActionResult> UpdateAddress(Guid id, [FromBody] UpdateShipmentAddressRequest request, CancellationToken ct)
    {
        var result = await deliveryService.UpdateAddressAsync(id, CurrentUserId, IsStaff, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var result = await deliveryService.CancelShipmentAsync(id, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }
}