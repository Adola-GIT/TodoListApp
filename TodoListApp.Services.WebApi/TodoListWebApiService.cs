using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public class TodoListWebApiService
    {
#pragma warning disable SA1309 // Field names should not begin with underscore
        private readonly HttpClient _httpClient;
#pragma warning restore SA1309 // Field names should not begin with underscore

        public TodoListWebApiService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        // US01: Get all to-do lists
        public async Task<List<TodoList>> GetTodoListsAsync()
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
#pragma warning disable S1075 // URIs should not be hardcoded
            var response = await this._httpClient.GetAsync("https://localhost:7081/api/todolists");
#pragma warning restore S1075 // URIs should not be hardcoded
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
#pragma warning disable CS8603 // Possible null reference return.
#pragma warning disable CA1869 // Cache and reuse 'JsonSerializerOptions' instances
            return JsonSerializer.Deserialize<List<TodoList>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
#pragma warning restore CA1869 // Cache and reuse 'JsonSerializerOptions' instances
#pragma warning restore CS8603 // Possible null reference return.
        }

        // US02: Add a new to-do list
        public async Task AddTodoListAsync(TodoList newList)
        {
            var jsonContent = JsonSerializer.Serialize(newList);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

#pragma warning disable S1075 // URIs should not be hardcoded
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this._httpClient.PostAsync("https://localhost:7081/api/todolists/TodoList", httpContent);
#pragma warning restore CA2234 // Pass system uri objects instead of strings
#pragma warning restore S1075 // URIs should not be hardcoded
            _ = response.EnsureSuccessStatusCode();
        }

        // US03: Delete a to-do list
        public async Task DeleteTodoListAsync(int id)
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this._httpClient.DeleteAsync($"https://localhost:7081/api/todolists/{id}");
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();
        }

        // US04: Update an existing to-do list
        public async Task UpdateTodoListAsync(TodoList updatedList)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            var response = await this._httpClient.PutAsJsonAsync($"https://localhost:7081/api/todolists/{updatedList.Id}", updatedList);
#pragma warning restore CA1062 // Validate arguments of public methods
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
