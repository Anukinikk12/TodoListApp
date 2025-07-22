using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Repositories;
public interface ITagRepository
{
    Task<List<Tags>> GetAllAsync();
    Task<Tags?> GetByIdAsync(int id);
    Task<Tags?> GetByNameAsync(string name);
    Task AddAsync(Tags tag);
    Task UpdateAsync(Tags tag);
    Task DeleteAsync(int id);
}
