using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace RozetkaClone.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;

public record DeleteProductImageCommand(int ProductId, int ImageId) : IRequest<bool>;
