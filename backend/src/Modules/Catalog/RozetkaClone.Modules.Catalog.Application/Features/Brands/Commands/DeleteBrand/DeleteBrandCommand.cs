using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace RozetkaClone.Modules.Catalog.Application.Features.Brands.Commands.DeleteBrand;

public record DeleteBrandCommand(int Id) : IRequest<bool>;
