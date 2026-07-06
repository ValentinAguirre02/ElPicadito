using Application.DTOs.User.Request;
using Application.DTOs.User.Response;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces; 

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new ConflictException("Email is already in use.");

        var hashedPassword = _passwordHasher.Hash(request.Password);
        var user = new User(request.Name, request.Email, hashedPassword, Domain.Enums.UserRole.Customer);

        await _userRepository.AddAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponse> UpdateUserAsync(int userId, UpdateUserRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser is not null && existingUser.Id != userId)
            throw new ConflictException("Email is already in use.");

        user.Update(request.Name, request.Email);
        await _userRepository.UpdateAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        if (!_passwordHasher.Verify(user.PasswordHash, request.CurrentPassword))
            throw new ConflictException("Current password is incorrect.");

        var newHashedPassword = _passwordHasher.Hash(request.NewPassword);
        user.UpdatePassword(newHashedPassword);
        await _userRepository.UpdateAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponse> ChangeRoleAsync(int userId, ChangeRoleRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        user.UpdateRole(request.Role);
        await _userRepository.UpdateAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponse> GetUserByIdAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        return MapToResponse(user);
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(MapToResponse);
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        await _userRepository.DeleteAsync(user);
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}