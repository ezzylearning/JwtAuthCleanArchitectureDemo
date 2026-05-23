using JwtAuthCleanArchitectureDemo.Application.Security;
using JwtAuthCleanArchitectureDemo.Domain.Users;

namespace JwtAuthCleanArchitectureDemo.Infrastructure.Security
{
    public class AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator) : IAuthService
    {
        public async Task<string> ValidateUserAsync(string email, string password)
        {
            var user = await userRepository.GetByEmailAsync(email);

            if (user is null || !passwordHasher.Verify(password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return jwtTokenGenerator.GenerateToken(user);
        }
    }
}
