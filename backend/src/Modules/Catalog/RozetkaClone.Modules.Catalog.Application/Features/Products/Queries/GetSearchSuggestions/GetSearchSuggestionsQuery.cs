using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.DTOs;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetSearchSuggestions;
public record GetSearchSuggestionsQuery(string Query) : IRequest<SearchSuggestionsDto>; 