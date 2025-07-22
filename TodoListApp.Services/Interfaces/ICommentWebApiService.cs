using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;
public interface ICommentWebApiService
{
    Task<List<CommentDto>> GetByTaskIdAsync(int taskId);
    Task<bool> AddAsync(CommentDto comment);
    Task<bool> UpdateAsync(int id, CommentDto comment);
    Task<bool> DeleteAsync(int id);
    Task<CommentDto?> GetByIdAsync(int id);
}
