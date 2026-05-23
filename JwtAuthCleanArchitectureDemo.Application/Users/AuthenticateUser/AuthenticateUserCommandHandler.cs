using JwtAuthCleanArchitectureDemo.Application.Security;
using JwtAuthCleanArchitectureDemo.Domain.Users;

using LiteBus.Commands.Abstractions;

namespace JwtAuthCleanArchitectureDemo.Application.Users.AuthenticateUser
{
    internal sealed class AuthenticateUserCommandHandler(
        IAuthService authService) : ICommandHandler<AuthenticateUserCommand, AuthenticateUserDto>
    {
        public async Task<AuthenticateUserDto> HandleAsync(
            AuthenticateUserCommand request, 
            CancellationToken cancellationToken = default)
        {
            var token = await authService.ValidateUserAsync(request.Email, request.Password);

            return new AuthenticateUserDto(token);
        }
    }
}
