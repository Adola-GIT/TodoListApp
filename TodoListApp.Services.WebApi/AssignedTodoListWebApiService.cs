using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Configuratios;
using TodoListApp.WebApi.Models.Results;

namespace TodoListApp.Services.WebApi
{
    public class AssignedTodoListWebApiService : IAssignedTodoListService
    {
        private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient httpClient;
        private readonly Uri baseUrl;

        public AssignedTodoListWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
            this.baseUrl = apiSettings?.Value.BaseUrl ?? new Uri(string.Empty);
        }

        public async Task<GetTodoListResult?> GetTodoListByIdAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{id}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<GetTodoListResult>(content, JsonSerializerOptions);
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            var jsonContent = JsonSerializer.Serialize(todoList);
#pragma warning disable CA2000 // Dispose objects before losing scope
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
#pragma warning restore CA2000 // Dispose objects before losing scope

            var requestUrl = new Uri(this.baseUrl, "assignedtodolists/TodoList");
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListAsync(int id)
        {
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{id}");
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListAsync(TodoList updatedtodoList)
        {
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{updatedtodoList?.Id}");
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, updatedtodoList);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task<List<TodoList>> GetTodoListsAsync(string? userId, string? searchName)
        {
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists?userId={userId}&searchName={searchName}");
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
#pragma warning disable CS8603 // Possible null reference return.
            return JsonSerializer.Deserialize<List<TodoList>>(content, JsonSerializerOptions);
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
