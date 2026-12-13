using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.DTOs;

public sealed record TokenDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);
