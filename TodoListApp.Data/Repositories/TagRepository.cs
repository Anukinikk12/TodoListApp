using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;

namespace TodoListApp.Data.Repositories;

public class TagRepository : ITagRepository
{
    private readonly TodoListDbContext _context;

    public TagRepository(TodoListDbContext context)
    {
        this._context = context;
    }

    public async Task<List<Tags>> GetAllAsync()
    {
        return await this._context.Tags.ToListAsync();
    }

    public async Task<Tags?> GetByIdAsync(int id)
    {
        return await this._context.Tags.FindAsync(id);
    }

    public async Task<Tags?> GetByNameAsync(string name)
    {
        return await this._context.Tags
            .FirstOrDefaultAsync(t => t.Name!.Equals(name, StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task AddAsync(Tags tag)
    {
        _ = this._context.Tags.Add(tag);
        _ = await this._context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tags tag)
    {
        _ = this._context.Tags.Update(tag);
        _ = await this._context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tag = await this.GetByIdAsync(id);
        if (tag != null)
        {
            _ = this._context.Tags.Remove(tag);
            _ = await this._context.SaveChangesAsync();
        }
    }
}
