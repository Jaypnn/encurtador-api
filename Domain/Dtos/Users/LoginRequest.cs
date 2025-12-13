namespace api.Domain.Dtos.Users;

public class LoginRequest
{
    public required string Indentifier { get; set; } = string.Empty;
    public required string Password { get; set; } = string.Empty;
}