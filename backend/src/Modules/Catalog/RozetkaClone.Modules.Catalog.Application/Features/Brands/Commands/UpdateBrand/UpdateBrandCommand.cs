using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.UpdateBrand;

public record UpdateBrandCommand(
    int Id,
    string Name,
    string? Description,
    string? LogoUrl
) : IRequest<bool>;
