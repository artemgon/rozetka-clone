using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Promotions.Application.DTOs;
using RozetkaClone.Modules.Promotions.Application.Services;
using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Api.Controllers.Promotions;

[ApiController]
[Route("api/promotions")]
public class PromotionsController(IPromotionService promotionService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPromotions([FromQuery] PromotionStatus? status, CancellationToken ct) =>
        Ok(await promotionService.GetPromotionsAsync(status, ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await promotionService.GetPromotionByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> CreatePromotion([FromBody] CreatePromotionRequest request, CancellationToken ct) =>
        Ok(await promotionService.CreatePromotionAsync(request, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> UpdatePromotion(Guid id, [FromBody] UpdatePromotionRequest request, CancellationToken ct)
    {
        var result = await promotionService.UpdatePromotionAsync(id, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangePromotionStatusRequest request, CancellationToken ct)
    {
        var result = await promotionService.ChangePromotionStatusAsync(id, request.Status, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> DeletePromotion(Guid id, CancellationToken ct)
    {
        var deleted = await promotionService.DeletePromotionAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("promo-codes")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> GetPromoCodes(CancellationToken ct) =>
        Ok(await promotionService.GetPromoCodesAsync(ct));

    [HttpPost("promo-codes")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> CreatePromoCode([FromBody] CreatePromoCodeRequest request, CancellationToken ct) =>
        Ok(await promotionService.CreatePromoCodeAsync(request, ct));

    [HttpPost("promo-codes/validate")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidatePromoCode([FromBody] ValidatePromoCodeRequest request, CancellationToken ct) =>
        Ok(await promotionService.ValidatePromoCodeAsync(request, ct));

    [HttpPost("promo-codes/apply")]
    [Authorize]
    public async Task<IActionResult> ApplyPromoCode([FromBody] ValidatePromoCodeRequest request, CancellationToken ct) =>
        Ok(await promotionService.ApplyPromoCodeAsync(request, ct));
}