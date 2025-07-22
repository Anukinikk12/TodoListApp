using TodoListApp.Domain.Entities;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces
{
    public interface ITodoTaskService
    {
        Task<IEnumerable<TodoTask>> GetAllAsync();
        Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId);
        Task<TodoTask?> GetByIdAsync(int id);
        Task<TodoTask> CreateAsync(TodoTask task, List<TagsDto> tags);
        Task<bool> UpdateAsync(TodoTask task);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(int userId);
        Task AddTagToTaskAsync(int taskId, int tagId);
        Task RemoveTagFromTaskAsync(int taskId, int tagId);
        Task UpdateTagsAsync(int taskId, IEnumerable<int> tagIds);
    }
}
