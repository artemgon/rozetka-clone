using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;

public record AddProductImageCommand(
    int ProductId,
    string ImageUrl,
    bool IsMain = false,
    int DisplayOrder = 0
) : IRequest<int?>;
