using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.Interfaces;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Domain.Entities;

namespace RozetkaClone.Modules.Catalog.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesHandler(ICategoryRepository categoryRepository) : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var allCategories = await categoryRepository.GetAllAsync(cancellationToken);
        return BuildTree(allCategories, null);
    }

    private static List<CategoryDto> BuildTree(List<Category> categories, int? parentId)
    {
        return [.. categories
            .Where(c => c.ParentCategoryId == parentId)
            .Select(c => new CategoryDto(
                Id: c.Id,
                Name: c.Name,
                NameEn: c.NameEn,
                ParentCategoryId: c.ParentCategoryId,
                ImageUrl: c.ImageUrl,
                Children:
                BuildTree(categories, c.Id)
            ))];
    }
}