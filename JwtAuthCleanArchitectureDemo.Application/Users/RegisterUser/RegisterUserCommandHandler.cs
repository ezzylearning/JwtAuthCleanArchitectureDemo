using JwtAuthCleanArchitectureDemo.Application.Security;
using JwtAuthCleanArchitectureDemo.Domain.Users;

using LiteBus.Commands.Abstractions;

namespace JwtAuthCleanArchitectureDemo.Application.Users.RegisterUser
{
    internal sealed class RegisterUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher) : ICommandHandler<RegisterUserCommand, Guid>
    {
        public async Task<Guid> HandleAsync(
            RegisterUserCommand request, 
            CancellationToken cancellationToken = default)
        {
            var hash = passwordHasher.Hash(request.Password);

            var user = User.Create(request.Email, request.FirstName, request.LastName, hash);

            await userRepository.AddAsync(user);

            return user.Id;
        }
    }
}
