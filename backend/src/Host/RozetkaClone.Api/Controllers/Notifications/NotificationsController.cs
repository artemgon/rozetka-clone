using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Notifications.Application.DTOs;
using RozetkaClone.Modules.Notifications.Application.Services;
using RozetkaClone.Modules.Notifications.Domain.Enums;

namespace RozetkaClone.Api.Controllers.Notifications;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsStaff =>
        User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Manager");

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Manager")]
    public async Task<IActionResult> Send([FromBody] SendNotificationRequest request, CancellationToken ct) =>
        Ok(await notificationService.SendAsync(request, ct));

    [HttpGet("my")]
    public async Task<IActionResult> GetMy([FromQuery] bool onlyUnread = false, CancellationToken ct = default) =>
        Ok(await notificationService.GetMyNotificationsAsync(CurrentUserId, onlyUnread, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await notificationService.GetByIdAsync(id, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin,Manager")]
    public async Task<IActionResult> GetAll(
        [FromQuery] NotificationChannel? channel,
        [FromQuery] NotificationStatus? status,
        CancellationToken ct) =>
        Ok(await notificationService.GetAllAsync(channel, status, ct));

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await notificationService.MarkAsReadAsync(id, CurrentUserId, IsStaff, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct) =>
        Ok(new { markedCount = await notificationService.MarkAllAsReadAsync(CurrentUserId, ct) });

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await notificationService.DeleteAsync(id, CurrentUserId, IsStaff, ct);
        return deleted ? NoContent() : NotFound();
    }
}