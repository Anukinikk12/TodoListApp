using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;

namespace TodoListApp.Services.Interfaces;
public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;
    public CommentService(ICommentRepository repository)
    {
        _repository = repository;
    }
    public Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId) =>
        _repository.GetByTaskIdAsync(taskId);

    public Task<Comment> AddAsync(Comment comment) =>
        _repository.AddAsync(comment);

    public Task<bool> UpdateAsync(Comment comment) =>
        _repository.UpdateAsync(comment);

    public Task<bool> DeleteAsync(int id) =>
        _repository.DeleteAsync(id);
    public Task<Comment?> GetByIdAsync(int id) =>
        _repository.GetByIdAsync(id);

}
