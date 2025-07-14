using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;

public interface ITodoTaskWebApiService
{
    Task<List<TodoTaskDto>> GetAllAsync();
    Task<TodoTaskDto?> GetByIdAsync(int id);
    Task<List<TodoTaskDto>> GetByTodoListIdAsync(int todoListId);
    Task<bool> AddAsync(TodoTaskDto model);
    Task<bool> UpdateAsync(int id, TodoTaskDto model);
    Task<bool> DeleteAsync(int id);
    Task<List<TodoTaskDto>> GetTasksByUserIdAsync(string userId);
}
