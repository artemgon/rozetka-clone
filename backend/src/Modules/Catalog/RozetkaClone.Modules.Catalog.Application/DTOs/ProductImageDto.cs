using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Catalog.Application.DTOs;

public record ProductImageDto(
    int Id,
    string ImageUrl,
    bool IsMain,
    int DisplayOrder
);
