namespace JwtAuthCleanArchitectureDemo.Domain.Users
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
    }
}
