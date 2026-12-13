using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Features.Authentication.Queries;
using RozetkaClone.Modules.Identity.Application.Features.Users.Commands;
using RozetkaClone.Modules.Identity.Application.Features.Users.Queries; 

namespace RozetkaClone.Api.Controllers.Identity;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe(CancellationToken cancellationToken)
    {
        var user = await sender.Send(new GetCurrentUserQuery(), cancellationToken);
        return user is not null ? Ok(user) : NotFound();
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPatch("me/avatar")]
    public async Task<IActionResult> UpdateAvatar(
        [FromBody] UpdateAvatarCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,Operator")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return user is not null ? Ok(user) : NotFound();
    }

    [HttpPost("staff")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<UserDto>> CreateStaff(
        [FromBody] CreateStaffCommand command,
        CancellationToken cancellationToken)
    {
        var created = await sender.Send(command, cancellationToken);
        return Ok(created);
    }

    [HttpPatch("{profileId:guid}/status")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> SetActiveStatus(
        Guid profileId,
        [FromBody] bool isActive,
        CancellationToken cancellationToken)
    {
        await sender.Send(new SetUserActiveStatusCommand(profileId, isActive), cancellationToken);
        return NoContent();
    }

    [HttpGet("staff")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<PagedUsersDto>> GetStaff(
        [FromQuery] string? searchTerm,
        [FromQuery] string? role,
        [FromQuery] bool? isActive,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] bool sortDescending = true,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetUsersQuery(true, searchTerm, role, isActive, sortBy, sortDescending, page, pageSize),
            cancellationToken);   
        return Ok(result);
    }

    [HttpGet("customers")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,Operator")]
    public async Task<ActionResult<PagedUsersDto>> GetCustomers(
        [FromQuery] string? searchTerm,
        [FromQuery] bool? isActive,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] bool sortDescending = true,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetUsersQuery(false, searchTerm, null, isActive, sortBy, sortDescending, page, pageSize),
            cancellationToken);   
        return Ok(result);
    }
}
