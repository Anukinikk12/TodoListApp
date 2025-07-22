using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;

namespace TodoListApp.Data.Repositories;
public class CommentRepository : ICommentRepository
{
    public readonly TodoListDbContext _context;
    public CommentRepository(TodoListDbContext context)
    {
        _context = context;
    }
    public async Task<Comment> AddAsync(Comment comment)
    {
        comment.CreatedAt = DateTime.UtcNow;

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return false;

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId)
    {
        return await _context.Comments.Where(c => c.TodoTaskId == taskId).ToListAsync();
    }

    public async Task<bool> UpdateAsync(Comment comment)
    {
        _context.Comments.Update(comment);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _context.Comments.FindAsync(id);
    }

}
