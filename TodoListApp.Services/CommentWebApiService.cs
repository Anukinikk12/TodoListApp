using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.Services
{
    public class CommentWebApiService : ICommentWebApiService
    {
        private readonly HttpClient _httpClient;

        public CommentWebApiService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<List<CommentDto>> GetByTaskIdAsync(int taskId)
        {
            var response = await this._httpClient.GetAsync($"api/comments/task/{taskId}");
            if (!response.IsSuccessStatusCode)
            {
                return [];
            }

            var result = await response.Content.ReadFromJsonAsync<List<CommentDto>>();
            return result ?? [];
        }

        public async Task<bool> AddAsync(CommentDto comment)
        {
            var response = await this._httpClient.PostAsJsonAsync("api/comments", comment);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, CommentDto comment)
        {
            var response = await this._httpClient.PutAsJsonAsync($"api/comments/{id}", comment);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await this._httpClient.DeleteAsync($"api/comments/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<CommentDto?> GetByIdAsync(int id)
        {
            return await this._httpClient.GetFromJsonAsync<CommentDto>($"api/comments/{id}");
        }
    }
}
