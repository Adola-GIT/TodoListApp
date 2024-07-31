// set of operations that can be performed on to-do lists.

using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Results;

namespace TodoListApp.Services
{
    public interface ITodoListService
    {
        Task<List<TodoList>?> GetTodoListsAsync(string? searchName);

        Task<GetTodoListResult?> GetTodoListByIdAsync(int id);

        Task AddTodoListAsync(TodoList todoList);

        Task UpdateTodoListAsync(TodoList updatedtodoList);

        Task DeleteTodoListAsync(int id);
    }
}
