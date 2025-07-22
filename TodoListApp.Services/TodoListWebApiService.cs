using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services;
public class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient _httpClient;

    public TodoListWebApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TodoListDto>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/todolists");

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            var exception = new Exception($"API Error: {response.StatusCode} - {message}");
            throw exception;
        }

        var result = await response.Content.ReadFromJsonAsync<List<TodoListDto>>();
        return result ?? [];
    }

    public async Task<TodoListDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<TodoListDto>($"api/todolists/{id}");
    }

    public async Task<bool> AddAsync(TodoListDto model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/todolists", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(TodoListDto model)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/todolists/{model.Id}", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/todolists/{id}");
        return response.IsSuccessStatusCode;
    }
}
