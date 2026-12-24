using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Favorites.Domain.Entities;

namespace RozetkaClone.Modules.Favorites.Application.Abstractions;

public interface IFavoriteRepository
{
    Task<List<FavoriteList>> GetUserListsAsync(Guid userId, CancellationToken ct = default);
    Task<FavoriteList?> GetListByIdAsync(Guid listId, Guid userId, CancellationToken ct = default);
    Task<FavoriteList?> GetDefaultListAsync(Guid userId, CancellationToken ct = default);
    Task AddListAsync(FavoriteList list, CancellationToken ct = default);
    void RemoveList(FavoriteList list);
    Task SaveChangesAsync(CancellationToken ct = default);
}


