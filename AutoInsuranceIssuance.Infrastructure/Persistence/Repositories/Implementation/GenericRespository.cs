using System.Linq.Expressions;
using AutoInsuranceIssuance.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Repositories.Implementation;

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

    public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        return await dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAll(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await context.CreateDbContextAsync(cancellationToken);
        return await dbContext.Set<TEntity>().Where(predicate).ToListAsync(cancellationToken);
    }
}