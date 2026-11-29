using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Domain.Entities;
using RozetkaClone.Modules.Catalog.Domain.Enums;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    int Id,
    string Name,
    string? NameEn,
    string? Description,
    string? DescriptionEn,
    string Sku,
    decimal Price,
    decimal? OldPrice,
    int StockQuantity,
    ProductStatus Status,
    bool IsFeatured,
    int CategoryId,
    int BrandId,
    string AttributesJson
) : IRequest<bool>;
