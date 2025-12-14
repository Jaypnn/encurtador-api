namespace api.Domain.Dtos.Users;

public class LoginResponse
{
    public required Guid UserId { get; set; }
    public required string Username { get; set; } = string.Empty;
    public string? Token { get; set; }
    public DateTime? ExpiresAt { get; set; }
}