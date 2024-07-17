using TodoListApp.WebApi.Models;

namespace TodoListApp.Services
{
    public interface ITodoListService
    {
        Task<List<TodoList>?> GetTodoListsAsync();

        Task<TodoList?> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList todoList);

        Task DeleteTodoListAsync(int id);

        Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId);

        Task<TodoItem?> GetTodoListItemByIdAsync(int id);

        Task AddTodoListItemAsync(TodoItem todoListItem);

        Task UpdateTodoListItemAsync(TodoItem todoListItem);

        Task DeleteTodoListItemAsync(int id);
    }
}
