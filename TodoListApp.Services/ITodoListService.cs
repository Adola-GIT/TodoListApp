using TodoListApp.WebApi.Models;

namespace TodoListApp.Services
{
    public interface ITodoListService
    {
        Task<List<TodoList>?> GetTodoListsAsync();

        Task<TodoList?> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList updatedtodoList);

        Task DeleteTodoListAsync(int id);
    }
}
