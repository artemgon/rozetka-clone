using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace RozetkaClone.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(int Id) : IRequest<bool>;
