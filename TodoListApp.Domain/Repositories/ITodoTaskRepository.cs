using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Repositories;
public interface ITodoTaskRepository
{
    Task<IEnumerable<TodoTask>> GetAllAsync();
    Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId);
    Task<TodoTask?> GetByIdAsync(int id);
    Task AddAsync(TodoTask task);
    Task UpdateAsync(TodoTask task);
    Task DeleteAsync(int id);
    Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(string userId);
}
