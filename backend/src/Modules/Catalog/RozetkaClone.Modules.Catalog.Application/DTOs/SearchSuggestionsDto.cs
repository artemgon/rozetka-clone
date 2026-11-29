using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Catalog.Application.DTOs;

public record ProductSuggestionDto(int Id, string Name, string? NameEn, decimal Price);
public record CategorySuggestionDto(int Id, string Name, string? NameEn);

public record SearchSuggestionsDto(
    List<ProductSuggestionDto> Products,
    List<CategorySuggestionDto> Categories
);
