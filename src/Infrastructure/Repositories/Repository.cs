using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

// Generic repository implementation for CRUD operations
public class Repository<T> : IRepository<T> where T : class
{
	// Database context
	private readonly AppDbContext _context;

	// DbSet for the entity type
	private readonly DbSet<T> _dbSet;

	// Constructor with dependency injection
	public Repository(AppDbContext context)
	{
		_context = context ?? throw new ArgumentNullException(nameof(context));
		_dbSet = context.Set<T>();
	}

	// Retrieve an entity by its ID
	public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
	}

	// Retrieve all entities
	public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return await _dbSet.ToListAsync(cancellationToken);
	}

	// Find entities based on a predicate
	public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
	{
		return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
	}

	// Add a new entity and save changes
	public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
	{
		await _dbSet.AddAsync(entity, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);
	}

	// Update an existing entity and save changes
	public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
	{
		_dbSet.Update(entity);
		await _context.SaveChangesAsync(cancellationToken);
	}

	// Delete an entity by ID and save changes
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var entity = await GetByIdAsync(id, cancellationToken);
		if (entity != null)
		{
			_dbSet.Remove(entity);
			await _context.SaveChangesAsync(cancellationToken);
		}
	}
}