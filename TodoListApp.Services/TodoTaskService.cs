using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services
{
    public class TodoTaskService : ITodoTaskService
    {
        private readonly ITodoTaskRepository _repository;

        public TodoTaskService(ITodoTaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TodoTask>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId)
        {
            return await _repository.GetAllByListIdAsync(todoListId);
        }

        public async Task<TodoTask?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<TodoTask> CreateAsync(TodoTask task)
        {
            await _repository.AddAsync(task);
            return task;
        }

        public async Task<bool> UpdateAsync(TodoTask task)
        {
            var existing = await _repository.GetByIdAsync(task.Id);
            if (existing == null) return false;

            existing.Description = task.Description;
            existing.IsCompleted = task.IsCompleted;
            existing.TodoListId = task.TodoListId;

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

        public async Task<List<TodoTaskDto>> GetByTodoListIdAsync(int todoListId)
        {
            var tasks = await _repository.GetAllByListIdAsync(todoListId);

            return tasks.Select(task => new TodoTaskDto
            {
                Id = task.Id,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                TodoListId = task.TodoListId
            }).ToList();
        }
    }
}
