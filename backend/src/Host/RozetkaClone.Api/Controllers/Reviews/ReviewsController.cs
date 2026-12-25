using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Reviews.Application.DTOs;
using RozetkaClone.Modules.Reviews.Application.Services;
using RozetkaClone.Modules.Reviews.Domain.Enums;

namespace RozetkaClone.Api.Controllers.Reviews;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsModerator =>
        User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("ContentManager");

    [HttpGet("product/{productId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductReviews(Guid productId, CancellationToken ct) =>
        Ok(await reviewService.GetProductReviewsAsync(productId, ct));

    [HttpGet("{reviewId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid reviewId, CancellationToken ct)
    {
        var result = await reviewService.GetByIdAsync(reviewId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request, CancellationToken ct) =>
        Ok(await reviewService.CreateReviewAsync(CurrentUserId, request, ct));

    [HttpPut("{reviewId:guid}")]
    [Authorize]
    public async Task<IActionResult> UpdateReview(Guid reviewId, [FromBody] UpdateReviewRequest request, CancellationToken ct)
    {
        var result = await reviewService.UpdateReviewAsync(reviewId, CurrentUserId, IsModerator, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{reviewId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(Guid reviewId, CancellationToken ct)
    {
        var deleted = await reviewService.DeleteReviewAsync(reviewId, CurrentUserId, IsModerator, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("moderation")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> GetForModeration(
        [FromQuery] ReviewStatus? status,
        [FromQuery] int? rating,
        [FromQuery] Guid? productId,
        CancellationToken ct) =>
        Ok(await reviewService.GetForModerationAsync(status, rating, productId, ct));

    [HttpPatch("{reviewId:guid}/status")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> ChangeStatus(Guid reviewId, [FromBody] ChangeReviewStatusRequest request, CancellationToken ct)
    {
        var result = await reviewService.ChangeStatusAsync(reviewId, request.Status, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{reviewId:guid}/reply")]
    [Authorize(Roles = "SuperAdmin,Admin,Manager,ContentManager")]
    public async Task<IActionResult> Reply(Guid reviewId, [FromBody] ReplyToReviewRequest request, CancellationToken ct)
    {
        var result = await reviewService.ReplyAsync(reviewId, request.ReplyText, ct);
        return result is null ? NotFound() : Ok(result);
    }
}