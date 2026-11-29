using MediatR;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetRelatedProducts;

public class GetRelatedProductsHandler(IProductRepository productRepository) : IRequestHandler<GetRelatedProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetRelatedProductsQuery request, CancellationToken cancellationToken)
    {
        var count = request.Count is < 1 or > 20 ? 6 : request.Count;
        var products = await productRepository.GetRelatedAsync(request.ProductId, count, cancellationToken);

        return [.. products
            .Select(p => new ProductDto(
                Id: p.Id,
                Name: p.Name ?? string.Empty,
                NameEn: p.NameEn,
                Description: p.Description,
                DescriptionEn: p.DescriptionEn,
                Sku: p.Sku ?? string.Empty,
                Price: p.Price,
                OldPrice: p.OldPrice,
                StockQuantity: p.StockQuantity,
                Status: p.Status.ToString(),
                AverageRating: p.AverageRating,
                ReviewsCount: p.ReviewsCount,
                SalesCount: p.SalesCount,
                IsFeatured: p.IsFeatured,
                BrandId: p.BrandId,
                BrandName: p.Brand.Name,
                CategoryId: p.CategoryId,
                CategoryName: p.Category.Name,
                AttributesJson: p.AttributesJson,
                CreatedAt: p.CreatedAt,
                Images: [.. p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.DisplayOrder)
                    .Select(i => new ProductImageDto(i.Id, i.ImageUrl, i.IsMain, i.DisplayOrder))]))];
    }
}