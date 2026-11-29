using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;

public class DeleteProductImageHandler(IProductRepository productRepository) : IRequestHandler<DeleteProductImageCommand, bool>
{
    public async Task<bool> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
    {
        var image = await productRepository.GetImageByIdAsync(request.ImageId, cancellationToken);
        if (image is null || image.ProductId != request.ProductId)
            return false;
        productRepository.RemoveImage(image);
        await productRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
