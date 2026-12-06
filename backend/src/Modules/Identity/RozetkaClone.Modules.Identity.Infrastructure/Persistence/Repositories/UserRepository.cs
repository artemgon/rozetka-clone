using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(IdentityDbContext dbContext) : IUserRepository
{
    public async Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.UserProfiles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<UserProfile?> GetByIdentityUserIdAsync(Guid identityUserId, CancellationToken cancellationToken = default)
    {
        return await dbContext.UserProfiles
            .FirstOrDefaultAsync(x => x.IdentityUserId == identityUserId, cancellationToken);
    }   
    public async Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        await dbContext.UserProfiles.AddAsync(profile, cancellationToken);
    }
    public void Update(UserProfile profile)
    {
        dbContext.UserProfiles.Update(profile);
    }

    public async Task SaveChangesAsync( CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
