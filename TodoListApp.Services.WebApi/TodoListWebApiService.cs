using System.Net.Http.Json;
using System.Text.Json;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public class TodoListWebApiService
    {
        private readonly HttpClient _httpClient;

        public TodoListWebApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // US01: Get all to-do lists
        public async Task<List<TodoList>> GetTodoListsAsync()
        {
            var response = await _httpClient.GetAsync("api/todolists");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TodoList>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // US02: Add a new to-do list
        public async Task AddTodoListAsync(TodoList newList)
        {
            var response = await _httpClient.PostAsJsonAsync("api/todolists", newList);
            response.EnsureSuccessStatusCode();
        }

        // US03: Delete a to-do list
        public async Task DeleteTodoListAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/todolists/{id}");
            response.EnsureSuccessStatusCode();
        }

        // US04: Update an existing to-do list
        public async Task UpdateTodoListAsync(TodoList updatedList)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/todolists/{updatedList.Id}", updatedList);
            response.EnsureSuccessStatusCode();
        }
    }
}
