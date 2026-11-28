using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.DTOs;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetSearchSuggestions;

public class GetSearchSuggestionsHandler (IProductRepository productRepository, ICategoryRepository categoryRepository) : IRequestHandler<GetSearchSuggestionsQuery, SearchSuggestionsDto>
{
    public async Task<SearchSuggestionsDto> Handle(GetSearchSuggestionsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return new SearchSuggestionsDto([], []);

        var term = request.Query.Trim().ToLower();

        var products = await productRepository.SearchSuggestionsAsync(term, 5,cancellationToken);
        var allCategories = await categoryRepository.GetAllAsync(cancellationToken);
        
        var matchedCategories = allCategories
            .Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.NameEn != null && c.NameEn.ToLower().Contains(term)))
            .Take(3)
            .Select(c => new CategorySuggestionDto(c.Id, c.Name, c.NameEn))
            .ToList();

        var matchedProducts = products
            .Select(p => new ProductSuggestionDto(p.Id, p.Name ?? string.Empty, p.NameEn, p.Price))
            .ToList();

        return new SearchSuggestionsDto(matchedProducts, matchedCategories);
    }       
}
