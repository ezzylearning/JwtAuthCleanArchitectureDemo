using JwtAuthCleanArchitectureDemo.Application.Security;
using JwtAuthCleanArchitectureDemo.Domain.Users;
using JwtAuthCleanArchitectureDemo.Infrastructure.Security;
using JwtAuthCleanArchitectureDemo.Infrastructure.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JwtAuthCleanArchitectureDemo.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            var currentAssembly = typeof(DependencyInjection).Assembly;
            string? connectionString = configuration.GetConnectionString("PremierLeagueApp");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'PremierLeagueApp' not found.");

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IAuthService, AuthService>();
            
            return services;
        }
    }
}
