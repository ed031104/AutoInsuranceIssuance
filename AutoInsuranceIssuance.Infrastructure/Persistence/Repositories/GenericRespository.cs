using AutoInsuranceIssuance.Application.Abstractions.Persistence;
using AutoInsuranceIssuance.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Repositories;

internal sealed class GenericRespository<TEntity>(IDbContextFactory<AutoInsuranceIssuanceDbContext> context)
    : IGenericRespository<TEntity> where TEntity : class
{
    public async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        dbContext.Set<TEntity>().Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        dbContext.Set<TEntity>().Update(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        dbContext.Set<TEntity>().Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        IQueryable<TEntity> query = dbContext.Set<TEntity>().AsNoTracking();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAll(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        IQueryable<TEntity> query = dbContext.Set<TEntity>().AsNoTracking();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.ToListAsync(cancellationToken);
    }
}