using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Favorites.Application.DTOs;

public record FavoriteItemDto(Guid Id, Guid ProductId, DateTime AddedAtUtc);

public record FavoriteListDto(
    Guid Id,
    string Name,
    bool IsDefault,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<FavoriteItemDto> Items);

public record CreateFavoriteListRequest(string Name);
public record RenameFavoriteListRequest(string Name);
public record AddFavoriteItemRequest(Guid ProductId);
