using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.DTOs;

public sealed record PagedUsersDto(
    IReadOnlyCollection<UserDto> Items,
    int TotalCount,
    int Page,
    int PageSize);
