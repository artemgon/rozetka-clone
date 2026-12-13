using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.DTOs;

public sealed record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? MiddleName,
    string FullName,
    string? PhoneNumber,
    string? AvatarUrl,
    bool IsStaff,
    bool IsActive,
    IReadOnlyCollection<string> Roles,
    DateTime CreatedAt);
