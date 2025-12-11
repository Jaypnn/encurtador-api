namespace api.entities;

public class User(string email, string username, string passwordHash)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = email;
    public string Username { get; set; } = username;
    public string PasswordHash { get; set; } = passwordHash;

    public ICollection<Link> Links { get; set; } = new List<Link>();
}