using MediatR;
using Microsoft.AspNetCore.Mvc;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.DeleteProduct;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetProductById;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetProducts;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetRelatedProducts;
using RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetSearchSuggestions;

namespace RozetkaClone.Api.Controllers.Catalog;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] GetProductsQuery query, CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var productId = await sender.Send(command, cancellationToken);
        return Ok(productId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("ID in URL does not match ID in body.");

        var updated = await sender.Send(command, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteProductCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{id:int}/related")]
    public async Task<ActionResult<List<ProductDto>>> GetRelated(int id, [FromQuery] int count = 6, CancellationToken cancellationToken = default)
    {
        var related = await sender.Send(new GetRelatedProductsQuery(id, count), cancellationToken);
        return Ok(related);
    }

    [HttpGet("suggestions")]
    public async Task<ActionResult<SearchSuggestionsDto>> GetSuggestions([FromQuery] string query, CancellationToken cancellationToken = default)
    {
        var suggestions = await sender.Send(new GetSearchSuggestionsQuery(query), cancellationToken);
        return Ok(suggestions);
    }

    [HttpPost("{id:int}/images")]
    public async Task<ActionResult<int>> AddImage(int id, [FromBody] AddProductImageCommand command, CancellationToken cancellationToken)
    {
        if (id != command.ProductId)
            return BadRequest("Product ID in the URL does not match the Product ID in the request body.");

        var imageId = await sender.Send(command, cancellationToken);
        return imageId is null ? NotFound() : Ok(imageId);
    }

    [HttpDelete("{id:int}/images/{imageId:int}")]
    public async Task<IActionResult> DeleteImage(int id, int imageId, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteProductImageCommand(id, imageId), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}