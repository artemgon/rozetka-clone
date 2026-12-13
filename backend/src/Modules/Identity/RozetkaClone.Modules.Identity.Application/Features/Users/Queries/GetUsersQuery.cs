using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Queries;

public sealed record GetUsersQuery(
    bool? IsStaff = null,
    string? SearchTerm = null,
    string? Role = null,
    bool? IsActive = null,
    string? SortBy = "createdAt",
    bool SortDescending = true,
    int Page = 1,
    int PageSize = 10) : IRequest<PagedUsersDto>;

public sealed class GetUsersQueryHandler(
    IIdentityService identityService) : IRequestHandler<GetUsersQuery, PagedUsersDto>
{
    public async Task<PagedUsersDto> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await identityService.GetUsersAsync(
            request.IsStaff,
            request.SearchTerm,
            request.Role,
            request.IsActive,
            request.SortBy,
            request.SortDescending,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}