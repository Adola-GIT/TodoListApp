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
        private readonly Uri? baseUrl;

        public AssignedTodoListWebApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            this.httpClient = httpClient;
#pragma warning disable CA1062 // Validate arguments of public methods
            this.baseUrl = apiSettings.Value.BaseUrl;
#pragma warning restore CA1062 // Validate arguments of public methods
        }

        public async Task<GetTodoListResult?> GetTodoListByIdAsync(int id)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{id}");
#pragma warning restore CS8604 // Possible null reference argument.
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

#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, "assignedtodolists/TodoList");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.PostAsync(requestUrl, httpContent);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTodoListAsync(int id)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{id}");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.DeleteAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTodoListAsync(TodoList updatedtodoList)
        {
#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CA1062 // Validate arguments of public methods
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists/{updatedtodoList.Id}");
#pragma warning restore CA1062 // Validate arguments of public methods
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.PutAsJsonAsync(requestUrl, updatedtodoList);
            _ = response.EnsureSuccessStatusCode();
        }

#pragma warning disable CS8613 // Nullability of reference types in return type doesn't match implicitly implemented member.
        public async Task<List<TodoList>?> GetTodoListsAsync(string? userId, string? searchName)
#pragma warning restore CS8613 // Nullability of reference types in return type doesn't match implicitly implemented member.
        {
#pragma warning disable CS8604 // Possible null reference argument.
            var requestUrl = new Uri(this.baseUrl, $"assignedtodolists?userId={userId}&searchName={searchName}");
#pragma warning restore CS8604 // Possible null reference argument.
            var response = await this.httpClient.GetAsync(requestUrl);
            _ = response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TodoList>>(content, JsonSerializerOptions);
        }
    }
}
