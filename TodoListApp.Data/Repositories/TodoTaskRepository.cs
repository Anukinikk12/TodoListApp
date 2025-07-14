using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;

namespace TodoListApp.Data.Repositories;

public class TodoTaskRepository : ITodoTaskRepository
{
    private readonly TodoListDbContext _context;

    public TodoTaskRepository(TodoListDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoTask>> GetAllByListIdAsync(int todoListId)
    {
        return await _context.TodoTasks
            .Where(task => task.TodoListId == todoListId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TodoTask>> GetAllAsync()
    {
        return await _context.TodoTasks
            .Include(t => t.TodoList)
            .ToListAsync();
    }

    public async Task<TodoTask?> GetByIdAsync(int id)
    {
        return await _context.TodoTasks
            .Include(t => t.TodoList)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    public async Task AddAsync(TodoTask task)
    {
        await _context.TodoTasks.AddAsync(task);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoTask task)
    {
        _context.TodoTasks.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.TodoTasks.FindAsync(id);
        if (entity != null)
        {
            _context.TodoTasks.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TodoTask>> GetTasksByUserIdAsync(string userId)
    {
        return await _context.TodoTasks
            .Where(t => t.AssignedUserId == userId)
            .ToListAsync();
    }
}

