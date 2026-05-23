using JwtAuthCleanArchitectureDemo.Domain.Users;

namespace JwtAuthCleanArchitectureDemo.Application.Security
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
