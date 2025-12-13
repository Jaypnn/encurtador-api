namespace api.Domain.Entities;

public class User(string email, string username, string passwordHash)
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = email;
    public string Username { get; set; } = username;
    public string PasswordHash { get; set; } = passwordHash;

    public ICollection<Link> Links { get; set; } = new List<Link>();
}