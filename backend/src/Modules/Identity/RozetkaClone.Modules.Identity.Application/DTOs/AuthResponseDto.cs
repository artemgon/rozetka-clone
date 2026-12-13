using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.DTOs;

public sealed record AuthResponseDto(
    UserDto User,
    TokenDto Tokens);