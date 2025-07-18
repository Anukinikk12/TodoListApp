using System.Net.Http.Json;
using TodoListApp.SharedLib.DTOs;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.Services;

public class UserWebApiService : IUserWebApiService
{
    private readonly HttpClient _httpClient;

    public UserWebApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<UserDto>($"api/users/{id}");
    }

    public async Task<UserDto?> GetByUsernameAsync(string username)
    {
        var users = await _httpClient.GetFromJsonAsync<List<UserDto>>($"api/users?username={username}");
        return users?.FirstOrDefault();
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<UserDto>>("api/users") ?? new List<UserDto>();
    }

    public async Task<bool> AddAsync(UserDto user)
    {
        var response = await _httpClient.PostAsJsonAsync("api/users", user);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, UserDto user)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/users/{user.Id}", user);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/users/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ValidateUserAsync(string username, string password)
    {
        var loginDto = new LoginDto
        {
            Username = username,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync("api/users/validate", loginDto);

        if (!response.IsSuccessStatusCode)
            return false;

        return await response.Content.ReadFromJsonAsync<bool>();
    }
}
