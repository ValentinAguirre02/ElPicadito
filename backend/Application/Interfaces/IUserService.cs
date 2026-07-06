using Application.DTOs.User.Request;
using Application.DTOs.User.Response;

namespace Application.Interfaces;

public interface IUserService
{
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);
    Task<UserResponse> UpdateUserAsync(int userId, UpdateUserRequest request);
    Task<UserResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task<UserResponse> ChangeRoleAsync(int userId, ChangeRoleRequest request);
    Task<UserResponse> GetUserByIdAsync(int userId);
    Task<IEnumerable<UserResponse>> GetAllUsersAsync();
    Task DeleteUserAsync(int userId);
}