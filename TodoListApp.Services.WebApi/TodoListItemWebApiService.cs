using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public class TodoListItemWebApiService : ITodoListItemService
    {
        private readonly HttpClient httpClient;

        public TodoListItemWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync()
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
#pragma warning disable S1075 // URIs should not be hardcoded
            var response = await this.httpClient.GetAsync("https://localhost:7081/api/todolists");
#pragma warning restore S1075 // URIs should not be hardcoded
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
#pragma warning disable CA1869 // Cache and reuse 'JsonSerializerOptions' instances
            return JsonSerializer.Deserialize<List<TodoItem>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
#pragma warning restore CA1869 // Cache and reuse 'JsonSerializerOptions' instances
        }

        public async Task<TodoItem?> GetTodoListItemByIdAsync(int id)
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this.httpClient.GetAsync($"https://localhost:7081/api/todoitems/{id}");
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
#pragma warning disable CA1869 // Cache and reuse 'JsonSerializerOptions' instances
            return JsonSerializer.Deserialize<TodoItem>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
#pragma warning restore CA1869 // Cache and reuse 'JsonSerializerOptions' instances
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            var jsonContent = JsonSerializer.Serialize(todoListItem);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

#pragma warning disable CA2234 // Pass system uri objects instead of strings
#pragma warning disable S1075 // URIs should not be hardcoded
            var response = await this.httpClient.PostAsync("https://localhost:7081/api/todoitems", httpContent);
#pragma warning restore S1075 // URIs should not be hardcoded
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this.httpClient.DeleteAsync($"https://localhost:7081/api/todolists/{id}");
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            var response = await this.httpClient.PutAsJsonAsync($"https://localhost:7081/api/todolists/{todoListItem.Id}", todoListItem);
#pragma warning restore CA1062 // Validate arguments of public methods
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
