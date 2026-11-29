using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.UpdateBrand;

public class UpdateBrandHandler(IBrandRepository brandRepository) : IRequestHandler<UpdateBrandCommand, bool>
{
    public async Task<bool> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await brandRepository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        if (brand is null)
            return false;
        
        brand.Name = request.Name;
        brand.Description = request.Description;
        brand.LogoUrl = request.LogoUrl;

        await brandRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
