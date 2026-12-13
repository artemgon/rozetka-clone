using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Identity.Application.Features.Roles.Commands;
using RozetkaClone.Modules.Identity.Application.Features.Roles.Queries;

namespace RozetkaClone.Api.Controllers.Identity;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public sealed class RolesController(ISender sender) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<IReadOnlyCollection<string>>> GetUserRoles(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var roles = await sender.Send(new GetUserRolesQuery(userId), cancellationToken);
        return Ok(roles);
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(
        [FromBody] AssignRoleCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoveRole(
        [FromBody] RemoveRoleCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }
}
