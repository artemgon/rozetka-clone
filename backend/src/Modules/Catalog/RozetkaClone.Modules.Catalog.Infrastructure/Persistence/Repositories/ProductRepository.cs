using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Catalog.Domain.Entities;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Infrastructure.Persistence.Repositories;

public class ProductRepository(CatalogDbContext context) : IProductRepository
{
    public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
        string? searchTerm = null,
        int? categoryId = null,
        int? brandId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? onlyDiscounted = null,
        bool? isFeatured = null,
        string? sortBy = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(term)) ||
                (p.NameEn != null && p.NameEn.ToLower().Contains(term)) ||
                (p.Description != null && p.Description.ToLower().Contains(term)) ||
                (p.Sku != null && p.Sku.ToLower().Contains(term)));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);
        
        if (brandId.HasValue)
            query = query.Where(p => p.BrandId == brandId.Value);
        
        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);
        
        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);
        
        if (onlyDiscounted == true)
            query = query.Where(p => p.OldPrice != null && p.OldPrice > p.Price);

        if (isFeatured == true)
            query = query.Where(p => p.IsFeatured);

        query = sortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.AverageRating),
            "reviews_count" => query.OrderByDescending(p => p.ReviewsCount),
            "popular" => query.OrderByDescending(p => p.SalesCount),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Product?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(product, cancellationToken);
    }

    public void Remove(Product product)
    {
        context.Products.Remove(product);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Product>> GetRelatedAsync(int productId, int count = 6, CancellationToken cancellationToken = default)
    {
        var targetProduct = await context.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.CategoryId })
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
        
        if (targetProduct is null)
            return [];

        return await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.Id != productId && p.CategoryId == targetProduct.CategoryId)
            .OrderByDescending(p => p.SalesCount)
            .ThenByDescending(p => p.AverageRating)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Product>> SearchSuggestionsAsync(string query, int count = 5, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var term = query.Trim().ToLower();

        return await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(term)) ||
                (p.NameEn != null && p.NameEn.ToLower().Contains(term)))
            .OrderByDescending(p => p.SalesCount)
            .ThenByDescending(p => p.AverageRating)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task AddImageAsync(ProductImage image, CancellationToken cancellationToken = default)
    {
        await context.ProductImages.AddAsync(image, cancellationToken);
    }

    public async Task<ProductImage?> GetImageByIdAsync(int imageId, CancellationToken cancellationToken = default)
    {
        return await context.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId, cancellationToken);
    }

    public void RemoveImage(ProductImage image)
    {
        context.ProductImages.Remove(image);
    }
}
