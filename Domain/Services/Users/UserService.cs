using api.Infrastructure.Data;
using api.Domain.Common;
using api.Domain.Dtos.Users;
using Microsoft.EntityFrameworkCore;
using api.Domain.Security;
using api.Domain.Entities;

namespace api.Domain.Services.Users;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(AppDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Guid>> CreateUserAsync(CreateUserRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var username = request.Username.Trim().ToLowerInvariant();

        var ExistingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email || u.Username == username);

        if (ExistingUser != null)
        {
            if (ExistingUser.Email == email)
            {
                return Result<Guid>.Fail("EmailAlreadyInUse", "The provided email is already in use.");
            }

            return Result<Guid>.Fail("UsernameAlreadyInUse", "The provided username is already in use.");
        }

        var user = new User(
            email,
            username);
        
        user.SetPassword(request.Password, _passwordHasher);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Result<Guid>.Ok(user.UserId);
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
    {
        if (request is null)
        {
            return Result<LoginResponse>.Fail("InvalidRequest", "The login request cannot be null.");
        }

        var identifier = request.Identifier?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(identifier))
        {
            return Result<LoginResponse>.Fail("InvalidIdentifier", "The identifier cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return Result<LoginResponse>.Fail("InvalidPassword", "The password cannot be empty.");
        }

        var user = identifier.Contains('@')
            ? await _context.Users.FirstOrDefaultAsync(u => u.Email == identifier)
            : await _context.Users.FirstOrDefaultAsync(u => u.Username == identifier);

        if (user is null || !user.VerifyPassword(request.Password, _passwordHasher))
            return Result<LoginResponse>.Fail("InvalidCredentials", "The provided credentials are invalid.");

        var response = new LoginResponse
        {
            UserId = user.UserId,
            Username = user.Username,
            ExpiresAt = null, // ToDo: implementar Token JWT
            Token = null // ToDo: implementar Token JWT
        };

        return Result<LoginResponse>.Ok(response);
    }
}