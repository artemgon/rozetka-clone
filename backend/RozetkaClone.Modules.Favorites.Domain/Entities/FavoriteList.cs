using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Favorites.Domain.Entities;

public class FavoriteList
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private readonly List<FavoriteItem> _items = new();
    public IReadOnlyCollection<FavoriteItem> Items => _items.AsReadOnly();

    private FavoriteList() { }

    public FavoriteList(Guid userId, string name, bool isDefault = false)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Name = name.Trim();
        IsDefault = isDefault;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("List name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public FavoriteItem AddItem(Guid productId)
    {
        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
            return existing;

        var item = new FavoriteItem(Id, productId);
        _items.Add(item);
        return item;
    }

    public bool RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            return false;

        _items.Remove(item);
        return true;
    }
}
