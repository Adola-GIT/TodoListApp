// set of operations that can be performed on to-do lists.

using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.Services
{
    public interface ITodoListItemService
    {
        Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId, string? searchTitle);

        Task<TodoItemDto?> GetTodoListItemByIdAsync(int id);

        Task AddTodoListItemAsync(TodoItem todoListItem);

        Task UpdateTodoListItemAsync(TodoItem todoListItem);

        Task DeleteTodoListItemAsync(int id);
    }
}
