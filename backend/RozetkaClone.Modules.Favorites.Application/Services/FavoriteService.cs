using RozetkaClone.Modules.Favorites.Application.Abstractions;
using RozetkaClone.Modules.Favorites.Application.DTOs;
using RozetkaClone.Modules.Favorites.Domain.Entities;

namespace RozetkaClone.Modules.Favorites.Application.Services;

public class FavoriteService(IFavoriteRepository repository) : IFavoriteService
{
    public async Task<List<FavoriteListDto>> GetMyListsAsync(Guid userId, CancellationToken ct = default)
    {
        var lists = await repository.GetUserListsAsync(userId, ct);

        if (lists.Count == 0)
        {
            var defaultList = new FavoriteList(userId, "Обране", isDefault: true);
            await repository.AddListAsync(defaultList, ct);
            await repository.SaveChangesAsync(ct);
            lists.Add(defaultList);
        }

        return [.. lists.Select(MapToDto)];
    }

    public async Task<FavoriteListDto> CreateListAsync(Guid userId, string name, CancellationToken ct = default)
    {
        var list = new FavoriteList(userId, name, isDefault: false);
        await repository.AddListAsync(list, ct);
        await repository.SaveChangesAsync(ct);
        return MapToDto(list);
    }

    public async Task<FavoriteListDto?> RenameListAsync(Guid userId, Guid listId, string newName, CancellationToken ct = default)
    {
        var list = await repository.GetListByIdAsync(listId, userId, ct);
        if (list is null) return null;

        list.Rename(newName);
        await repository.SaveChangesAsync(ct);
        return MapToDto(list);
    }

    public async Task<bool> DeleteListAsync(Guid userId, Guid listId, CancellationToken ct = default)
    {
        var list = await repository.GetListByIdAsync(listId, userId, ct);
        if (list is null) return false;

        repository.RemoveList(list);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    public async Task<FavoriteListDto?> AddItemToListAsync(Guid userId, Guid listId, Guid productId, CancellationToken ct = default)
    {
        var list = await repository.GetListByIdAsync(listId, userId, ct);
        if (list is null) return null;

        list.AddItem(productId);
        await repository.SaveChangesAsync(ct);
        return MapToDto(list);
    }

    public async Task<FavoriteListDto?> RemoveItemFromListAsync(Guid userId, Guid listId, Guid productId, CancellationToken ct = default)
    {
        var list = await repository.GetListByIdAsync(listId, userId, ct);
        if (list is null) return null;

        list.RemoveItem(productId);
        await repository.SaveChangesAsync(ct);
        return MapToDto(list);
    }

    private static FavoriteListDto MapToDto(FavoriteList list) =>
        new(
            list.Id,
            list.Name,
            list.IsDefault,
            list.CreatedAtUtc,
            [.. list.Items.Select(i => new FavoriteItemDto(i.Id, i.ProductId, i.AddedAtUtc))]
        );
}