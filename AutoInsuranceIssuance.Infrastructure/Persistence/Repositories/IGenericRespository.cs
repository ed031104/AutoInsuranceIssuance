using System.Linq.Expressions;

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Repositories;

public interface IGenericRespository<TEntity> where TEntity : class
{
    
    /// <summary>
    /// Creates a new entity in the data store.
    /// </summary>
    /// <param name="entity">The entity to create.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>The created entity.</returns>
    Task<TEntity> CreateAsync(
        TEntity entity, 
        CancellationToken cancellationToken = default
    );

    
    /// <summary>
    /// Updates an existing entity in the data store.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>The updated entity.</returns>
    Task<TEntity> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Deletes an entity from the data store.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>The deleted entity.</returns>
    Task<TEntity> DeleteAsync(
        TEntity entity,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Retrieves the first entity that matches the specified predicate.
    /// </summary>
    /// <param name="predicate">An optional expression used to filter entities.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>The matching entity, or the default value if no entity is found.</returns>
    Task<TEntity> GetAsync(
        Expression<Func<TEntity, bool>>? predicate = null, 
        CancellationToken cancellationToken = default
    );

    
    /// <summary>
    /// Retrieves entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">An optional expression used to filter entities.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>A read-only list of matching entities.</returns>
    Task<IReadOnlyList<TEntity>> GetAll(
        Expression<Func<TEntity, bool>>? predicate = null, 
        CancellationToken cancellationToken = default
    );
}