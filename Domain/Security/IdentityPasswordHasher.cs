using Microsoft.AspNetCore.Identity;

namespace api.Domain.Security;

public class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<Object> _hasher;

    public IdentityPasswordHasher()
    {
        _hasher = new PasswordHasher<Object>();
    }

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(
            null!,
            hashedPassword,
            providedPassword
            );

        return result == PasswordVerificationResult.Success;
    }
}