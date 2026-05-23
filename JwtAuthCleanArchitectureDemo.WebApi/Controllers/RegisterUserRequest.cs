namespace JwtAuthCleanArchitectureDemo.Web.API
{
    public record RegisterUserRequest(
        string Email,
        string FirstName,
        string LastName,
        string Password);
}
