using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.DatabaseInterface
{
    public interface ITodoListDatabaseService
    {
        Task<List<TodoList>?> GetTodoListsAsync(string? searchName);

        Task<TodoList?> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList updatedtodoList);

        Task DeleteTodoListAsync(int id);
    }
}
