using TodoListApp.Domain.Entities;

namespace TodoListApp.Services.Interfaces;

public interface ITodoListService
{
    Task<IEnumerable<TodoList>> GetAllAsync();
    Task<TodoList?> GetByIdAsync(int id);
    Task<TodoList> CreateAsync(TodoList todoList);
    Task<bool> UpdateAsync(TodoList todoList);
    Task<bool> DeleteAsync(int id);
}
