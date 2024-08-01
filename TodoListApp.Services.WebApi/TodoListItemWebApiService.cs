using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Configuratios;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.Services.WebApi
{
    public class TodoListItemWebApiService : ITodoListItemService
    {
        private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient httpClient;
        private readonly Uri baseUrl;

        public TodoListItemWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
            this.baseUrl = apiSettings?.Value.BaseUrl ?? new Uri(string.Empty);
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId, string? searchTitle)
        {
            var requestUrl = new Uri(this.baseUrl, $"todoListItems?listId={todoListId}&searchTitle={searchTitle}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TodoItem>>(content, JsonSerializerOptions);
        }

        public async Task<TodoItemDto?> GetTodoListItemByIdAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"todolistItems/{id}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TodoItemDto>(content, JsonSerializerOptions);
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            var jsonContent = JsonSerializer.Serialize(todoListItem);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

            var requestUrl = new Uri(this.baseUrl, "todolistitems");
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"todolistItems/{id}");
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
            var requestUrl = new Uri(this.baseUrl, $"todolistitems/{todoListItem?.Id}");
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, todoListItem);
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
