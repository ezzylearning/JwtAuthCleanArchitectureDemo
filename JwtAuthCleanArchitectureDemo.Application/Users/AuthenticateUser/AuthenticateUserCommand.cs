using LiteBus.Commands.Abstractions;

namespace JwtAuthCleanArchitectureDemo.Application.Users.AuthenticateUser
{
    public record AuthenticateUserCommand(
        string Email, 
        string Password) : ICommand<AuthenticateUserDto>;
}
