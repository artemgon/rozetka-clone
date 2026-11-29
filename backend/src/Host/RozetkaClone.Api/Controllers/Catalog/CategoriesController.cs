using MediatR;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;
using RozetkaClone.Modules.Catalog.Application.Features.Categories.Queries.GetCategories;
using RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;
using RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;

namespace RozetkaClone.Api.Controllers.Catalog;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCategoriesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var categoryId = await sender.Send(command, cancellationToken);
        return Ok(categoryId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest("ID in the URL does not match ID in the request body.");
        }
        var updated = await sender.Send(command, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteCategoryCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}