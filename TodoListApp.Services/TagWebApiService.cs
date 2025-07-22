using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services;

public class TagWebApiService : ITagWebApiService
{
    private readonly HttpClient _httpClient;

    public TagWebApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<TagsDto>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/tags");

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Failed to fetch tags. Status: {response.StatusCode}, Body: {content}");
        }

        return await response.Content.ReadFromJsonAsync<IEnumerable<TagsDto>>() ?? [];
    }


    public async Task<TagsDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<TagsDto>($"api/tags/{id}");
    }

    public async Task<TagsDto?> CreateAsync(TagsDto tagDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/tags", tagDto);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TagsDto>();
        }
        return null;
    }

    public async Task<bool> UpdateAsync(int id, TagsDto tagDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/tags/{id}", tagDto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/tags/{id}");
        return response.IsSuccessStatusCode;
    }
}

