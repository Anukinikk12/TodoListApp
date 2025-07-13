using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;

namespace TodoListApp.Data.Repositories;
public class TodoListRepository : ITodoListRepository
{
    private readonly TodoListDbContext _context;

    public TodoListRepository(TodoListDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        return await _context.TodoLists.Include(t => t.Tasks).ToListAsync();
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        return await _context.TodoLists.Include(t => t.Tasks).FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(TodoList todoList)
    {
        _context.TodoLists.Add(todoList);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoList todoList)
    {
        _context.TodoLists.Update(todoList);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.TodoLists.FindAsync(id);
        if (entity != null)
        {
            _context.TodoLists.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
