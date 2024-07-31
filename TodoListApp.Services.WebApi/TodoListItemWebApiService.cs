using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Configuratios;

namespace TodoListApp.Services.WebApi
{
    public class TodoListItemWebApiService : ITodoListItemService
    {
        private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient httpClient;
        private readonly Uri? baseUrl;

        public TodoListItemWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
#pragma warning disable CA1062 // Validate arguments of public methods
            this.baseUrl = apiSettings.Value.BaseUrl;
#pragma warning restore CA1062 // Validate arguments of public methods
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId, string? searchTitle)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"todoListItems?listId={todoListId}&searchTitle={searchTitle}");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TodoItem>>(content, JsonSerializerOptions);
        }

        public async Task<TodoItem?> GetTodoListItemByIdAsync(int id)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"todolistItems/{id}");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TodoItem>(content, JsonSerializerOptions);
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            var jsonContent = JsonSerializer.Serialize(todoListItem);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, "todolistitems");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"todolistItems/{id}");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CA1062 // Validate arguments of public methods
            var requestUrl = new Uri(this.baseUrl, $"todolistitems/{todoListItem.Id}");
#pragma warning restore CA1062 // Validate arguments of public methods
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, todoListItem);
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
