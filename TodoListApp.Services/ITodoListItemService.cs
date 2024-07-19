using TodoListApp.WebApi.Models;

namespace TodoListApp.Services
{
    public interface ITodoListItemService
    {
        Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId);

        Task<TodoItem?> GetTodoListItemByIdAsync(int id);

        Task AddTodoListItemAsync(TodoItem todoListItem);

        Task UpdateTodoListItemAsync(TodoItem todoListItem);

        Task DeleteTodoListItemAsync(int id);
    }
}
