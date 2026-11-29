using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Catalog.Application.DTOs;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Queries.GetRelatedProducts;

public record GetRelatedProductsQuery(int ProductId, int Count = 6) : IRequest<List<ProductDto>>;