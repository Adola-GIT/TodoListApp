using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.WebApi
{
    public interface ITodoListServiceWebAPI
    {
        Task<List<TodoList>> GetTodoListsAsync();

        Task<TodoList> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList todoList);

        Task DeleteTodoListAsync(int id);

        void AddTodoItem(TodoItem todoItem);

        bool UpdateTodoListAsync(TodoItem todoItem);

        Task<bool> UpdateTodoItemAsync(TodoItem todoItem);

        Task AddTodoItemAsync(TodoItem todoItem);

        Task<bool> DeleteTodoItemAsync(int id);
    }
}
