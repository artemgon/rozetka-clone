using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryHandler(ICategoryRepository categoryRepository) : IRequestHandler<DeleteCategoryCommand, bool>
{
    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        if (category is null)
            return false;

        categoryRepository.Remove(category);
        await categoryRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
