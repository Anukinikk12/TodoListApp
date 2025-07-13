using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;
public interface ITodoListWebApiService
{
    Task<List<TodoListDto>> GetAllAsync();
    Task<TodoListDto?> GetByIdAsync(int id);
    Task<bool> AddAsync(TodoListDto model);
    Task<bool> UpdateAsync(TodoListDto model);
    Task<bool> DeleteAsync(int id);
}
