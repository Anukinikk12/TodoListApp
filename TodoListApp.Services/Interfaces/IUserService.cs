using TodoListApp.Domain.Entities;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;
public interface IUserService
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<IEnumerable<User>> GetAllAsync();
    Task AddAsync(UserDto user);
    Task UpdateAsync(UserDto user);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> ExistsAsync(string username);
    Task<bool> ValidateUserAsync(string username, string password);
}
