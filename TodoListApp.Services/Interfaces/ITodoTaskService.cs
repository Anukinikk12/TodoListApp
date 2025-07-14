using TodoListApp.Domain.Entities;

namespace TodoListApp.Services.Interfaces
{
    public interface ITodoTaskService
    {
        Task<IEnumerable<TodoTask>> GetAllAsync();
        Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId);
        Task<TodoTask?> GetByIdAsync(int id);
        Task<TodoTask> CreateAsync(TodoTask task);
        Task<bool> UpdateAsync(TodoTask task);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(string userId);
    }
}
