using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.DeleteBrand;

public class DeleteBrandHandler(IBrandRepository brandRepository) : IRequestHandler<DeleteBrandCommand, bool>
{
    public async Task<bool> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await brandRepository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        if (brand is null)
            return false;

        brandRepository.Remove(brand);
        await brandRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
