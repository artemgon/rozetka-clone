using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductHandler(IProductRepository productRepository) : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        
        if (product is null)
            return false;
        
        product.Name = request.Name;
        product.NameEn = request.NameEn;
        product.Description = request.Description;
        product.DescriptionEn = request.DescriptionEn;
        product.Sku = request.Sku;
        product.Price = request.Price;
        product.OldPrice = request.OldPrice;
        product.StockQuantity = request.StockQuantity;
        product.Status = request.Status;
        product.IsFeatured = request.IsFeatured;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        product.AttributesJson = string.IsNullOrWhiteSpace(request.AttributesJson) ? "{}" : request.AttributesJson;

        await productRepository.SaveChangesAsync(cancellationToken);
        return true;
    }   
}
