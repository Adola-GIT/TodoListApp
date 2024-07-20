using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public class TodoListWebApiService : ITodoListService
    {
        private readonly HttpClient httpClient;

        public TodoListWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<TodoList>?> GetTodoListsAsync()
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
#pragma warning disable S1075 // URIs should not be hardcoded
            var response = await this.httpClient.GetAsync("https://localhost:7081/api/todolists");
#pragma warning restore S1075 // URIs should not be hardcoded
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

#pragma warning disable CA1869 // Cache and reuse 'JsonSerializerOptions' instances
            return JsonSerializer.Deserialize<List<TodoList>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
#pragma warning restore CA1869 // Cache and reuse 'JsonSerializerOptions' instances
        }

        public async Task<TodoList?> GetTodoListByIdAsync(int id)
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this.httpClient.GetAsync($"https://localhost:7081/api/todolists/{id}");
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
#pragma warning disable CA1869 // Cache and reuse 'JsonSerializerOptions' instances
            return JsonSerializer.Deserialize<TodoList>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
#pragma warning restore CA1869 // Cache and reuse 'JsonSerializerOptions' instances
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            var jsonContent = JsonSerializer.Serialize(todoList);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

#pragma warning disable CA2234 // Pass system uri objects instead of strings
#pragma warning disable S1075 // URIs should not be hardcoded
            var response = await this.httpClient.PostAsync("https://localhost:7081/api/todolists/TodoList", httpContent);
#pragma warning restore S1075 // URIs should not be hardcoded
#pragma warning restore CA2234 // Pass system uri objects instead of strings

            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListAsync(int id)
        {
#pragma warning disable CA2234 // Pass system uri objects instead of strings
            var response = await this.httpClient.DeleteAsync($"https://localhost:7081/api/todolists/{id}");
#pragma warning restore CA2234 // Pass system uri objects instead of strings
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListAsync(TodoList updatedtodoList)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            var response = await this.httpClient.PutAsJsonAsync($"https://localhost:7081/api/todolists/{updatedtodoList.Id}", updatedtodoList);
#pragma warning restore CA1062 // Validate arguments of public methods
            _ = response.EnsureSuccessStatusCode();
        }
    }
}
