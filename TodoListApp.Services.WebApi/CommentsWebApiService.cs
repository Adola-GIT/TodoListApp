using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Configuratios;

namespace TodoListApp.Services.WebApi
{
    public class CommentsWebApiService : ICommentsDatabaseService
    {
        private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient httpClient;
        private readonly Uri baseUrl;

        public CommentsWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
            this.baseUrl = apiSettings?.Value.BaseUrl ?? new Uri(string.Empty);
        }

        public async Task<List<Comment>?> GetCommentsAsync()
        {
            var requestUrl = new Uri(this.baseUrl, $"comments");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Comment>>(content, JsonSerializerOptions);
        }

        public async Task<Comment?> GetCommentByIdAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"comments/{id}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Comment>(content, JsonSerializerOptions);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            var jsonContent = JsonSerializer.Serialize(comment);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

            var requestUrl = new Uri(this.baseUrl, "comments");
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateCommentAsync(Comment updatedComment)
        {
            var requestUrl = new Uri(this.baseUrl, $"comments/{updatedComment?.Id}");
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, updatedComment);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteCommentAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"comments/{id}");
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
