using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Claims;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace RozetkaClone.Modules.Identity.Infrastructure.Identity;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var value = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
    public bool IsStaff => bool.TryParse(User?.FindFirstValue("is_staff"), out var isStaff) && isStaff;
    public IReadOnlyCollection<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];
}
    