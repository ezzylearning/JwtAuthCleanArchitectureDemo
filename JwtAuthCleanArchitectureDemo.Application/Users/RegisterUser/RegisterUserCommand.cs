using LiteBus.Commands.Abstractions;

namespace JwtAuthCleanArchitectureDemo.Application.Users.RegisterUser
{
    public record RegisterUserCommand(
        string Email,
        string FirstName,
        string LastName,
        string Password) : ICommand<Guid>;
}
