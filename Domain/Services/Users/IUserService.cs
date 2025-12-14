using api.Domain.Dtos.Users;
using api.Domain.Entities;

namespace api.Domain.Services.Users;

public interface IUserService
{
    Task<Guid> CreateUserAsync(CreateUserRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
}