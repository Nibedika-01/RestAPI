using System.Linq.Expressions;

namespace Infrastructure.Repositories;

// Generic repository interface for CRUD operations on any entity
public interface IRepository<T> where T : class
{
    // Retrieve a single entity by its ID
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Retrieve all entities
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    // Find entities based on a condition
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    // Add a new entity
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    // Update an existing entity
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    // Delete an entity by ID
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}