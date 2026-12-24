using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Favorites.Domain.Entities;

public class FavoriteItem
{
    public Guid Id { get; private set; }
    public Guid FavoriteListId { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTime AddedAtUtc { get; private set; }

    public FavoriteList FavoriteList { get; private set; } = null!;

    private FavoriteItem() { }

    public FavoriteItem(Guid favoriteListId, Guid productId)
    {
        Id = Guid.NewGuid();
        FavoriteListId = favoriteListId;
        ProductId = productId;
        AddedAtUtc = DateTime.UtcNow;
    }
}