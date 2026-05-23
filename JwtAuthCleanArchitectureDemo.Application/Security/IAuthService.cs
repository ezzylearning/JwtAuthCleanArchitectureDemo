namespace JwtAuthCleanArchitectureDemo.Application.Security
{
    public interface IAuthService
    {
        Task<string> ValidateUserAsync(string email, string password);
    }
}
