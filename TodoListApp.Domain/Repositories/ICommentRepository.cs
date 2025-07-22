using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Repositories
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
        Task<Comment> AddAsync(Comment comment);
        Task<bool> UpdateAsync(Comment comment);
        Task<bool> DeleteAsync(int id);
        Task<Comment?> GetByIdAsync(int id);
    }
}
