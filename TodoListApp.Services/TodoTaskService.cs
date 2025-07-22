using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services
{
    public class TodoTaskService : ITodoTaskService
    {
        private readonly ITodoTaskRepository _repository;
        private readonly ITagService _tagService;

        public TodoTaskService(ITodoTaskRepository repository, ITagService tagService)
        {
            _repository = repository;
            _tagService = tagService;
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

        public async Task<TodoTask> CreateAsync(TodoTask task, List<TagsDto> tags)
        {
            _ = await _repository.AddAsync(task, tags);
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

        public async Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(int userId) =>
        await _repository.GetTasksByUserIdAsync(userId);

        public async Task AddTagToTaskAsync(int taskId, int tagId)
        {
            var tag = await _tagService.GetByIdAsync(tagId);
            if (tag == null)
                throw new KeyNotFoundException($"Tag with Id {tagId} not found.");

            await _repository.AddTagToTaskAsync(taskId, tagId);
        }

        public async Task RemoveTagFromTaskAsync(int taskId, int tagId)
        {
            var tag = await _tagService.GetByIdAsync(tagId);
            if (tag == null)
                throw new KeyNotFoundException($"Tag with Id {tagId} not found.");

            await _repository.RemoveTagFromTaskAsync(taskId, tagId);
        }

        public async Task UpdateTagsAsync(int taskId, IEnumerable<int> tagIds)
        {
            foreach (var tagId in tagIds)
            {
                var tag = await _tagService.GetByIdAsync(tagId);
                if (tag == null)
                    throw new KeyNotFoundException($"Tag with Id {tagId} not found.");
            }

            await _repository.UpdateTagsAsync(taskId, tagIds);
        }
    }
}
