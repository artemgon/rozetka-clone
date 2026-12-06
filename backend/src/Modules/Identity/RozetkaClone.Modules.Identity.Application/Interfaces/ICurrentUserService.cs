using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool IsStaff { get; }
    IReadOnlyCollection<string> Roles { get; }
}
