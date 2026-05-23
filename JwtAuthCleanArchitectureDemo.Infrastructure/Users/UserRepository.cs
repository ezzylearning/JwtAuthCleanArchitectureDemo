using JwtAuthCleanArchitectureDemo.Domain.Users;

using Microsoft.EntityFrameworkCore;

namespace JwtAuthCleanArchitectureDemo.Infrastructure.Users
{
    public class UserRepository(
        AppDbContext context) : IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task AddAsync(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
        }
    }
}
