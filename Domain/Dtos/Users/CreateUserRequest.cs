namespace api.Domain.Dtos.Users;

public class CreateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public required string Username { get; set; } = string.Empty;
    public required string Password { get; set; } = string.Empty;
}