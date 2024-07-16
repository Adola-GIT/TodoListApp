using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database
{
    public interface ITodoListService
    {
        Task<List<TodoList>> GetTodoListsAsync();

        Task<TodoList> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList todoList);

        Task DeleteTodoListAsync(int id);
    }
}
