using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryHandler(ICategoryRepository categoryRepository) : IRequestHandler<UpdateCategoryCommand, bool>

{
    public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdForUpdateAsync(request.Id, cancellationToken);

        if (category is null)
            return false;

        category.Name = request.Name;
        category.NameEn = request.NameEn;
        category.ParentCategoryId = request.ParentCategoryId;
        category.ImageUrl = request.ImageUrl;

        await categoryRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
