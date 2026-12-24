using RozetkaClone.Modules.Favorites.Application.DTOs;

namespace RozetkaClone.Modules.Favorites.Application.Services;

public interface IFavoriteService
{
    Task<List<FavoriteListDto>> GetMyListsAsync(Guid userId, CancellationToken ct = default);
    Task<FavoriteListDto> CreateListAsync(Guid userId, string name, CancellationToken ct = default);
    Task<FavoriteListDto?> RenameListAsync(Guid userId, Guid listId, string newName, CancellationToken ct = default);
    Task<bool> DeleteListAsync(Guid userId, Guid listId, CancellationToken ct = default);
    Task<FavoriteListDto?> AddItemToListAsync(Guid userId, Guid listId, Guid productId, CancellationToken ct = default);
    Task<FavoriteListDto?> RemoveItemFromListAsync(Guid userId, Guid listId, Guid productId, CancellationToken ct = default);
}