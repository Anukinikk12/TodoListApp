using System.Security.Cryptography;
using System.Text;
using TodoListApp.Domain.Entities;
using TodoListApp.SharedLib.DTOs;
using TodoListApp.Domain.Repositories;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _userRepository.GetByUsernameAsync(username);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public static void ValidateAddUser(UserDto user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (string.IsNullOrWhiteSpace(user.Password))
            throw new ArgumentException(nameof(user.Password));
    }

    public async Task AddAsync(UserDto user)
    {
        ValidateAddUser(user);

        var entity = new User
        {
            Username = user.Username,
            Email = user.Email,
            PasswordHash = HashPassword(user.Password!)
        };

        await _userRepository.AddAsync(entity);
    }

    public static void ValidateUpdateUser(UserDto user)
    {
        ArgumentNullException.ThrowIfNull(user);
    }

    public async Task UpdateAsync(UserDto user)
    {
        ValidateUpdateUser(user);

        var entity = await _userRepository.GetByIdAsync(user.Id) ?? throw new InvalidOperationException($"User with ID {user.Id} not found.");
        entity.Username = user.Username;
        entity.Email = user.Email;

        if (!string.IsNullOrEmpty(user.Password))
        {
            entity.PasswordHash = HashPassword(user.Password);
        }

        await _userRepository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null;
    }

    public async Task<bool> ExistsAsync(string username)
    {
        return await _userRepository.ExistsAsync(username);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
#pragma warning disable CA1850 // Prefer static 'HashData' method over 'ComputeHash'
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static bool VerifyPassword(string enteredPassword, string storedHash)
    {
        var enteredHash = HashPassword(enteredPassword);
        return enteredHash == storedHash;
    }

    public async Task<bool> ValidateUserAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null)
            return false;

        return HashPassword(password) == user.PasswordHash;
    }
}
