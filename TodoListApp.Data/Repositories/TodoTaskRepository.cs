using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Data.Repositories;

public class TodoTaskRepository : ITodoTaskRepository
{
    private readonly TodoListDbContext _context;

    public TodoTaskRepository(TodoListDbContext context)
    {
        this._context = context;
    }

    public async Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId)
    {
        return await this._context.TodoTasks
            .Where(task => task.TodoListId == todoListId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TodoTask>> GetAllAsync()
    {
        return await this._context.TodoTasks
            .Include(t => t.Tags)
            .Include(t => t.TodoList)
            .ToListAsync();
    }

    public async Task<TodoTask?> GetByIdAsync(int id)
    {
        return await this._context.TodoTasks
            .Include(t => t.Tags)
            .Include(t => t.TodoList)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    public async Task<TodoTask> AddAsync(TodoTask task, List<TagsDto> tags)
    {
        _ = await this._context.TodoTasks.AddAsync(task);
        _ = await this._context.SaveChangesAsync();

        foreach (var tag in tags)
        {
            var existingTag = await this._context.Tags
                .FirstOrDefaultAsync(t => t.Name == tag.Name);

            if (existingTag == null)
            {
                existingTag = new Tags { Name = tag.Name };
                _ = this._context.Tags.Add(existingTag);
                _ = await this._context.SaveChangesAsync();
            }

            var exists = await this._context.TaskTags.AnyAsync(tt =>
                tt.TodoTaskId == task.Id && tt.TagId == existingTag.Id);

            if (!exists)
            {
                var taskTag = new TaskTag
                {
                    TodoTaskId = task.Id,
                    TagId = existingTag.Id
                };
                _ = this._context.TaskTags.Add(taskTag);
            }
        }

        _ = await this._context.SaveChangesAsync();

        var loaded = await this._context.TodoTasks
            .Include(t => t.TagsLink)
            .ThenInclude(tt => tt.Tag)
            .FirstOrDefaultAsync(t => t.Id == task.Id);

        return loaded!;
    }


    public async Task UpdateAsync(TodoTask task)
    {
        _ = this._context.TodoTasks.Update(task);
        _ = await this._context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this._context.TodoTasks.FindAsync(id);
        if (entity != null)
        {
            _ = this._context.TodoTasks.Remove(entity);
            _ = await this._context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(int userId)
    {
        return await this._context.TodoTasks
            .Where(t => t.AssignedUserId == userId)
            .ToListAsync();
    }

    public async Task AddTagToTaskAsync(int taskId, int tagId)
    {
        var taskExists = await this._context.TodoTasks.AnyAsync(t => t.Id == taskId);
        var tagExists = await this._context.Tags.AnyAsync(t => t.Id == tagId);

        if (!taskExists || !tagExists)
        {
            throw new KeyNotFoundException("Task or Tag not found.");
        }

        var existingLink = await this._context.TaskTags
            .FirstOrDefaultAsync(tt => tt.TodoTaskId == taskId && tt.TagId == tagId);

        if (existingLink != null)
        {
            return;
        }

        var taskTag = new TaskTag
        {
            TodoTaskId = taskId,
            TagId = tagId,
            TodoTask = null,
            Tag = null
        };

        _ = await this._context.TaskTags.AddAsync(taskTag);
        _ = await this._context.SaveChangesAsync();
    }


    public async Task RemoveTagFromTaskAsync(int taskId, int tagId)
    {
        var existingLink = await this._context.TaskTags
            .FirstOrDefaultAsync(tt => tt.TodoTaskId == taskId && tt.TagId == tagId);

        if (existingLink != null)
        {
            _ = this._context.TaskTags.Remove(existingLink);
            _ = await this._context.SaveChangesAsync();
        }
    }

    public async Task UpdateTagsAsync(int taskId, IEnumerable<int> tagIds)
    {
        var existingLinks = await this._context.TaskTags
            .Where(tt => tt.TodoTaskId == taskId)
            .ToListAsync();

        var toRemove = existingLinks.Where(tt => !tagIds.Contains(tt.TagId)).ToList();
        if (toRemove.Count != 0)
        {
            this._context.TaskTags.RemoveRange(toRemove);
        }
        var existingTagIds = existingLinks.Select(tt => tt.TagId).ToHashSet();
        var toAdd = tagIds.Where(id => !existingTagIds.Contains(id))
                          .Select(id => new TaskTag { TodoTaskId = taskId, TagId = id });

        await this._context.TaskTags.AddRangeAsync(toAdd);

        _ = await this._context.SaveChangesAsync();
    }

}

