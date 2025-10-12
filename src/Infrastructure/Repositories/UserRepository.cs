using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

// User-specific repository implementing IUserRepository
public class UserRepository : Repository<User>, IUserRepository
{
    // Constructor with dependency injection
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    // Retrieve a user by ID
    public async Task<User?> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    // Retrieve a user by username
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return (await FindAsync(u => u.Username == username)).FirstOrDefault();
    }

    // Retrieve a user by email - Returns null if not found (important for registration check)
    public async Task<User?> GetByEmailAsync(string email)
    {
        return (await FindAsync(u => u.Email == email)).FirstOrDefault();
    }

    // Add a new user
    public async Task AddAsync(User user)
    {
        await base.AddAsync(user);
    }

    // Update an existing user
    public async Task UpdateAsync(User user)
    {
        await base.UpdateAsync(user);
    }

    // Delete a user by ID
    public async Task DeleteAsync(int id)
    {
        await base.DeleteAsync(id);
    }

    // Retrieve all users
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }
}