using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Favorites.Application.Abstractions;
using RozetkaClone.Modules.Favorites.Domain.Entities;

namespace RozetkaClone.Modules.Favorites.Infrastructure.Persistence.Repositories;

public class FavoriteRepository(FavoritesDbContext dbContext) : IFavoriteRepository
{
    public Task<List<FavoriteList>> GetUserListsAsync(Guid userId, CancellationToken ct = default) =>
        dbContext.FavoriteLists
            .Include(l => l.Items)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.IsDefault)
            .ThenBy(l => l.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<FavoriteList?> GetListByIdAsync(Guid listId, Guid userId, CancellationToken ct = default) =>
        dbContext.FavoriteLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == listId && l.UserId == userId, ct);

    public Task<FavoriteList?> GetDefaultListAsync(Guid userId, CancellationToken ct = default) =>
        dbContext.FavoriteLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.UserId == userId && l.IsDefault, ct);

    public Task AddListAsync(FavoriteList list, CancellationToken ct = default) =>
        dbContext.FavoriteLists.AddAsync(list, ct).AsTask();

    public void RemoveList(FavoriteList list) =>
        dbContext.FavoriteLists.Remove(list);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}