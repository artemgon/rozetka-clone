using MediatR;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.CreateBrand;
using RozetkaClone.Modules.Catalog.Application.Features.Brands.Queries.GetBrands;
using RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.UpdateBrand;
using RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.DeleteBrand;

namespace RozetkaClone.Api.Controllers.Catalog;

[ApiController]
[Route("api/[controller]")]
public class BrandsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BrandDto>>> GetAll(CancellationToken cancellationToken)
    {
        var brands = await sender.Send(new GetBrandsQuery(), cancellationToken);
        return Ok(brands);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateBrandCommand command, CancellationToken cancellationToken)
    {
        var brandId = await sender.Send(command, cancellationToken);
        return Ok(brandId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBrandCommand command, CancellationToken cancellationToken)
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
        var deleted = await sender.Send(new DeleteBrandCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

