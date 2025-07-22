using TodoListApp.Domain.Entities;
namespace TodoListApp.Services.Interfaces;

public interface ITagService
{
    Task<List<Tags>> GetAllAsync();
    Task<Tags?> GetByIdAsync(int id);
    Task<Tags?> GetByNameAsync(string name);
    Task AddAsync(Tags tag);
    Task UpdateAsync(Tags tag);
    Task DeleteAsync(int id);
}

