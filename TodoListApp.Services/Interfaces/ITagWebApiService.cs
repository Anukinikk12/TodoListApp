using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services.Interfaces;
public interface ITagWebApiService
{
    Task<IEnumerable<TagsDto>> GetAllAsync();
    Task<TagsDto?> GetByIdAsync(int id);
    Task<TagsDto?> CreateAsync(TagsDto tagDto);
    Task<bool> UpdateAsync(int id, TagsDto tagDto);
    Task<bool> DeleteAsync(int id);
}
