using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Catalog.Domain.Entities;
using RozetkaClone.Modules.Catalog.Infrastructure.Persistence;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Infrastructure.Persistence.Repositories;

public class CategoryRepository(CatalogDbContext сontext) : ICategoryRepository
{
    public async Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await сontext.Categories.ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await сontext.Categories.FindAsync([ id ], cancellationToken);
    }
    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await сontext.Categories.AddAsync(category, cancellationToken);
    }
    
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await сontext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await сontext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public void Remove(Category category)
    {
        сontext.Categories.Remove(category);
    }
}
