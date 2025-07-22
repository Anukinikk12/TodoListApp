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
    Task<List<TodoTaskDto>> GetTasksByUserIdAsync(int userId);
    Task AddTagToTaskAsync(int taskId, int tagId);
    Task RemoveTagFromTaskAsync(int taskId, int tagId);
    Task UpdateTagsAsync(int taskId, IEnumerable<int> tagIds);
}
