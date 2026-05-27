namespace TaskManager.Domain.Entities
{
    public class User
    {
        private User(Guid id, string name, string email, string passwordHash)
        {
            Id = id; Name = name; Email = email; PasswordHash = passwordHash;
        }

        public Guid Id { get; init; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public static User CreateUser(string name, string email, string passwordHash)
        {
            return new User(Guid.NewGuid(), name, email, passwordHash);
        }

        public static User FromExisting(Guid id, string name, string email, string passwordHash)
        {
            return new User(id, name, email, passwordHash);
        }
    }
}
