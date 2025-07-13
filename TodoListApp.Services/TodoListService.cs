using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.Services;
public class TodoListService : ITodoListService
{
    private readonly ITodoListRepository _repository;

    public TodoListService(ITodoListRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<TodoList> CreateAsync(TodoList todoList)
    {
        await _repository.AddAsync(todoList);
        return todoList;
    }

    public async Task<bool> UpdateAsync(TodoList todoList)
    {
        var existing = await _repository.GetByIdAsync(todoList.Id);
        if (existing == null) return false;

        existing.Title = todoList.Title;
        existing.Description = todoList.Description;
        existing.IsCompleted = todoList.IsCompleted;

        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
