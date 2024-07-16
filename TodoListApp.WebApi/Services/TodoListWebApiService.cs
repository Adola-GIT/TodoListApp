using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services
{
    public class TodoListWebApiService
    {
        private readonly HttpClient _httpClient;

        public TodoListWebApiService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<List<TodoList>> GetTodoListsAsync()
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await this._httpClient.GetFromJsonAsync<List<TodoList>>("api/todolists");
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<TodoList> GetTodoListAsync(int id)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await this._httpClient.GetFromJsonAsync<TodoList>($"api/todolist/{id}");
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task AddTodoListAsync(TodoList todolist)
        {
#pragma warning disable IDE0058 // Expression value is never used
            await this._httpClient.PostAsJsonAsync("api/todolists", todolist);
#pragma warning restore IDE0058 // Expression value is never used
        }

        public async Task updateTodoListAsync(TodoList todoList)
        {
#pragma warning disable IDE0058 // Expression value is never used
            await this._httpClient.PutAsJsonAsync($"api/todolists/{todoList.Id}", todoList);
#pragma warning restore IDE0058 // Expression value is never used
        }

        public async Task DeletetodoListAsync(int id)
        {
#pragma warning disable IDE0058 // Expression value is never used
            await this._httpClient.DeleteAsync($"api/todolists/{id}");
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}


