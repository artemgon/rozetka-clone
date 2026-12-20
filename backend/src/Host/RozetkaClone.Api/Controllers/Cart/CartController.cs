using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Cart.Application.DTOs;
using RozetkaClone.Modules.Cart.Application.Interfaces;
using System.Security.Claims;

namespace RozetkaClone.Api.Controllers.Cart;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController(ICartService cartService) : ControllerBase
{
    private Guid GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(claim!);
    }

    [HttpGet]
    public async Task<ActionResult<CartResponse>> GetCart(CancellationToken ct)
        => Ok(await cartService.GetCartAsync(GetUserId(), ct));

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> AddItem([FromBody] AddToCartRequest request, CancellationToken ct)
        => Ok(await cartService.AddItemAsync(GetUserId(), request, ct));

    [HttpPatch("items/{productId:guid}")]
    public async Task<ActionResult<CartResponse>> UpdateItem(
        Guid productId,
        [FromBody] UpdateCartItemRequest request,
        CancellationToken ct)
        => Ok(await cartService.UpdateItemAsync(GetUserId(), productId, request, ct));

    [HttpDelete("items/{productId:guid}")]
    public async Task<ActionResult<CartResponse>> RemoveItem(Guid productId, CancellationToken ct)
        => Ok(await cartService.RemoveItemAsync(GetUserId(), productId, ct));

    [HttpDelete]
    public async Task<IActionResult> ClearCart(CancellationToken ct)
    {
        await cartService.ClearCartAsync(GetUserId(), ct);
        return NoContent();
    }
}