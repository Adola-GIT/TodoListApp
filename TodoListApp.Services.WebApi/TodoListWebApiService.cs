using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public class TodoListWebApiService : ITodoListService
    {
        private readonly ITodoListService todoListServiceWebApi;

        public TodoListWebApiService(ITodoListService todoListServiceWebApi)
        {
            this.todoListServiceWebApi = todoListServiceWebApi;
        }

        public async Task<List<TodoList>?> GetTodoListsAsync()
        {
            return await this.todoListServiceWebApi.GetTodoListsAsync();
        }

        public async Task<TodoList?> GetTodoListByIdAsync(int id)
        {
            return await this.todoListServiceWebApi.GetTodoListByIdAsync(id);
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            await this.todoListServiceWebApi.AddTodoListAsync(todoList);
        }

        public async Task UpdateTodoListAsync(TodoList todoList)
        {
            await this.todoListServiceWebApi.UpdateTodoListAsync(todoList);
        }

        public async Task DeleteTodoListAsync(int id)
        {
            await this.todoListServiceWebApi.DeleteTodoListAsync(id);
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId)
        {
            return await this.todoListServiceWebApi.GetTodoListItemsAsync(todoListId);
        }

        public async Task<TodoItem?> GetTodoListItemByIdAsync(int id)
        {
            return await this.todoListServiceWebApi.GetTodoListItemByIdAsync(id);
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            await this.todoListServiceWebApi.AddTodoListItemAsync(todoListItem);
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
            await this.todoListServiceWebApi.UpdateTodoListItemAsync(todoListItem);
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
            await this.todoListServiceWebApi.DeleteTodoListItemAsync(id);
        }
    }
}
