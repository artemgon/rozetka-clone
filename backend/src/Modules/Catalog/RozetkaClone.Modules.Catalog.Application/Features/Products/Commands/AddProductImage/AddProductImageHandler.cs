using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;
using RozetkaClone.Modules.Catalog.Domain.Entities;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;

public class AddProductImageHandler(IProductRepository productRepository) : IRequestHandler<AddProductImageCommand, int?>
{
    public async Task<int?> Handle(AddProductImageCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
            return null;
        var image = new ProductImage
        {
            ProductId = request.ProductId,
            ImageUrl = request.ImageUrl,
            IsMain = request.IsMain,
            DisplayOrder = request.DisplayOrder
        };
        await productRepository.AddImageAsync(image, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);
        return image.Id;
    }
}