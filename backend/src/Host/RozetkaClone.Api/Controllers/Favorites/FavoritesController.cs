using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Favorites.Application.DTOs;
using RozetkaClone.Modules.Favorites.Application.Services;

namespace RozetkaClone.Api.Controllers.Favorites;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoritesController(IFavoriteService favoriteService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetMyLists(CancellationToken ct) =>
        Ok(await favoriteService.GetMyListsAsync(CurrentUserId, ct));

    [HttpPost]
    public async Task<IActionResult> CreateList([FromBody] CreateFavoriteListRequest request, CancellationToken ct) =>
        Ok(await favoriteService.CreateListAsync(CurrentUserId, request.Name, ct));

    [HttpPatch("{listId:guid}")]
    public async Task<IActionResult> RenameList(Guid listId, [FromBody] RenameFavoriteListRequest request, CancellationToken ct)
    {
        var result = await favoriteService.RenameListAsync(CurrentUserId, listId, request.Name, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{listId:guid}")]
    public async Task<IActionResult> DeleteList(Guid listId, CancellationToken ct)
    {
        var deleted = await favoriteService.DeleteListAsync(CurrentUserId, listId, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{listId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid listId, [FromBody] AddFavoriteItemRequest request, CancellationToken ct)
    {
        var result = await favoriteService.AddItemToListAsync(CurrentUserId, listId, request.ProductId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{listId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid listId, Guid productId, CancellationToken ct)
    {
        var result = await favoriteService.RemoveItemFromListAsync(CurrentUserId, listId, productId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}