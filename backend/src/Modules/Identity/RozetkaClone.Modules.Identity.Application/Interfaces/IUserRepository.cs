using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Domain.Entities;

namespace RozetkaClone.Modules.Identity.Application.Interfaces;

public interface IUserRepository
{
    Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserProfile?> GetByIdentityUserIdAsync(Guid identityUserId, CancellationToken cancellationToken = default);
    Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
    void Update(UserProfile userProfile);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
