using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;
public interface IUserWebApiService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?> GetByUsernameAsync(string username);
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<bool> AddAsync(UserDto user);
    Task<bool> UpdateAsync(int id, UserDto user);
    Task<bool> DeleteAsync(int id);
    Task<bool> ValidateUserAsync(string username, string password);
}
