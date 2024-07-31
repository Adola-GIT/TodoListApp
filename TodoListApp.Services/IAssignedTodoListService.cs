using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Results;

namespace TodoListApp.Services
{
    public interface IAssignedTodoListService
    {
        Task<List<TodoList>> GetTodoListsAsync(string? userId, string? searchName);

        Task<GetTodoListResult?> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList updatedtodoList);

        Task DeleteTodoListAsync(int id);
    }
}
