namespace JwtAuthCleanArchitectureDemo.Domain.Users
{
    public class User : BaseEntity
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;

        private User() { }

        private User(
            string email, 
            string firstName, 
            string lastName, 
            string passwordHash)
        {
            Id = Guid.NewGuid();

            Email = email;
            FirstName = firstName;
            LastName = lastName;
            PasswordHash = passwordHash;
        }

        public static User Create(
            string email, 
            string firstName, 
            string lastName, 
            string passwordHash)
        {
            return new User(
                email, 
                firstName, 
                lastName, 
                passwordHash);
        }
    }
}
