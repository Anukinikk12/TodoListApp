using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Repositories;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagsRepository;

        public TagService(ITagRepository tagsRepository)
        {
            _tagsRepository = tagsRepository;
        }

        public Task<List<Tags>> GetAllAsync() => _tagsRepository.GetAllAsync();

        public Task<Tags?> GetByIdAsync(int id) => _tagsRepository.GetByIdAsync(id);

        public Task<Tags?> GetByNameAsync(string name) => _tagsRepository.GetByNameAsync(name);

        public Task AddAsync(Tags tag) => _tagsRepository.AddAsync(tag);

        public Task UpdateAsync(Tags tag) => _tagsRepository.UpdateAsync(tag);

        public Task DeleteAsync(int id) => _tagsRepository.DeleteAsync(id);

    }
}
