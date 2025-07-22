using TodoListApp.Domain.Entities;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Domain.Repositories;
public interface ITodoTaskRepository
{
    Task<IEnumerable<TodoTask>> GetAllAsync();
    Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId);
    Task<TodoTask?> GetByIdAsync(int id);
    Task<TodoTask> AddAsync(TodoTask task, List<TagsDto> tags);
    Task UpdateAsync(TodoTask task);
    Task DeleteAsync(int id);
    Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(int userId);
    Task AddTagToTaskAsync(int taskId, int tagId);
    Task RemoveTagFromTaskAsync(int taskId, int tagId);
    Task UpdateTagsAsync(int taskId, IEnumerable<int> tagIds);
}
