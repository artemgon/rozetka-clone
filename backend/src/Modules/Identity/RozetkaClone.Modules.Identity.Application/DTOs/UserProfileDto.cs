using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.DTOs;

public sealed record UserProfileDto(
    Guid Id,
    Guid IdentityUserId,
    string Email,
    string FirstName,
    string LastName,
    string? MiddleName,
    string? PhoneNumber,
    string? AvatarUrl,
    DateTime? DateOfBirth,
    bool IsStaff,
    bool IsActive,
    IReadOnlyCollection<string> Roles);
