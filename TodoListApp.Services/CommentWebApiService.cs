using System.Net.Http.Json;
using TodoListApp.SharedLib.DTOs;

public class CommentWebApiService : ICommentWebApiService
{
    private readonly HttpClient _httpClient;

    public CommentWebApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CommentDto>> GetByTaskIdAsync(int taskId)
    {
        var response = await _httpClient.GetAsync($"api/comments/task/{taskId}");
        if (!response.IsSuccessStatusCode)
            return new List<CommentDto>();

        var result = await response.Content.ReadFromJsonAsync<List<CommentDto>>();
        return result ?? new List<CommentDto>();
    }

    public async Task<bool> AddAsync(CommentDto comment)
    {
        var response = await _httpClient.PostAsJsonAsync("api/comments", comment);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, CommentDto comment)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/comments/{id}", comment);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/comments/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<CommentDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<CommentDto>($"api/comments/{id}");
    }
}
