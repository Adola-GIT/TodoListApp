using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Configuratios;

namespace TodoListApp.Services.WebApi
{
    public class TagsWebApiService : ITagsService
    {
        private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient httpClient;
        private readonly Uri baseUrl;

        public TagsWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
            this.baseUrl = apiSettings?.Value.BaseUrl ?? new Uri(string.Empty);
        }

        public async Task<List<Tag>?> GetTagsAsync(string? searchName = null)
        {
            var requestUrl = new Uri(this.baseUrl, $"tags?searchName={searchName}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Tag>>(content, JsonSerializerOptions);
        }

        public async Task<Tag?> GetTagByIdAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"tags/{id}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Tag>(content, JsonSerializerOptions);
        }

        public async Task AddTagAsync(Tag tag)
        {
            var jsonContent = JsonSerializer.Serialize(tag);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

            var requestUrl = new Uri(this.baseUrl, "tags");
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTagAsync(Tag updatedTag)
        {
            var requestUrl = new Uri(this.baseUrl, $"tags/{updatedTag?.Id}");
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, updatedTag);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTagAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"tags/{id}");
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
