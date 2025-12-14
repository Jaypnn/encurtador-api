using api.Domain.Security;

namespace api.Domain.Entities;

public class User
{
    public Guid UserId { get; private set; } = Guid.NewGuid();
    public string Email { get; private set; } = default!;
    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public ICollection<Link> Links { get; private set; } = new List<Link>();

    private User() { }

    public User(string email, string username)
    {
        Email = email;
        Username = username;
    }

    public void SetPassword(string password, IPasswordHasher hasher)
    {
        PasswordHash = hasher.HashPassword(password);
    }

    public bool VerifyPassword(string password, IPasswordHasher hasher)
    {
        return hasher.VerifyPassword(PasswordHash, password);
    }


}