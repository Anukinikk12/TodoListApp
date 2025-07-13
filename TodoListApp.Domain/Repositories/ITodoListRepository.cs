using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Repositories;
public interface ITodoListRepository
{
    Task<IEnumerable<TodoList>> GetAllAsync();
    Task<TodoList?> GetByIdAsync(int id);
    Task AddAsync(TodoList todoList);
    Task UpdateAsync(TodoList todoList);
    Task DeleteAsync(int id);
}
