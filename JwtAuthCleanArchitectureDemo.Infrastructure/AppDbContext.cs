using JwtAuthCleanArchitectureDemo.Domain.Users;

using Microsoft.EntityFrameworkCore;

namespace JwtAuthCleanArchitectureDemo.Infrastructure
{
    public class AppDbContext(
        DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
    }
}
