using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

// Database context for managing entity sets and configurations
public class AppDbContext : DbContext
{
    // DbSet for User entities
    public DbSet<User> Users { get; set; }

    // Constructor accepting DbContext options
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Configure entity mappings and constraints
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Call base implementation
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            // Set primary key
            entity.HasKey(u => u.Id);

            // Configure Username as required with max length of 50
            entity.Property(u => u.Username)
                  .IsRequired()
                  .HasMaxLength(50);

            // Configure Email as required with max length of 100
            entity.Property(u => u.Email)
                  .IsRequired()
                  .HasMaxLength(100);

            // Configure PasswordHash as required
            entity.Property(u => u.PasswordHash)
                  .IsRequired();

            // Configure CreatedAt with default value of UTC now
            entity.Property(u => u.CreatedAt)
                  .HasDefaultValueSql("GETUTCDATE()");

        });
    }
}