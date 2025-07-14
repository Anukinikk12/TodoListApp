using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services;

public class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private readonly HttpClient _httpClient;

    public TodoTaskWebApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TodoTaskDto>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/todotasks");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new Exception($"API Error: {response.StatusCode} - {message}");
        }

        var result = await response.Content.ReadFromJsonAsync<List<TodoTaskDto>>();
        return result ?? new List<TodoTaskDto>();
    }

    public async Task<TodoTaskDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<TodoTaskDto>($"api/todotasks/{id}");
    }

    public async Task<bool> AddAsync(TodoTaskDto model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/todotasks", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, TodoTaskDto model)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/todotasks/{id}", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/todotasks/{id}");
        return response.IsSuccessStatusCode;
    }
    public async Task<List<TodoTaskDto>> GetByTodoListIdAsync(int todoListId)
    {
        var response = await _httpClient.GetAsync($"api/todotasks/bylist/{todoListId}");
        if (!response.IsSuccessStatusCode)
            return new List<TodoTaskDto>();

        var result = await response.Content.ReadFromJsonAsync<List<TodoTaskDto>>();
        return result ?? new List<TodoTaskDto>();
    }

    public async Task<List<TodoTaskDto>> GetTasksByUserIdAsync(string userId)
    {
        var response = await _httpClient.GetAsync($"api/todotasks/assigned/{userId}");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new Exception($"API Error: {response.StatusCode} - {message}");
        }
        var result = await response.Content.ReadFromJsonAsync<List<TodoTaskDto>>();
        return result ?? new List<TodoTaskDto>();
    }

}
