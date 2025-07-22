using TodoListApp.Domain.Entities;

namespace TodoListApp.Services.Interfaces;
public interface ICommentService
{
    Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
    Task<Comment> AddAsync(Comment comment);
    Task<bool> UpdateAsync(Comment comment);
    Task<bool> DeleteAsync(int id);
    Task<Comment?> GetByIdAsync(int id);

}
