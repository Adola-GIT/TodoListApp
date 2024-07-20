using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class TodoListDatabaseService : ITodoListService
    {
        private readonly TodoListDbContext context;

        public TodoListDatabaseService(TodoListDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            this.context = context;
        }

        public async Task<List<TodoList>?> GetTodoListsAsync()
        {
            return await this.context.TodoList.ToListAsync();
        }

        public async Task<TodoList?> GetTodoListByIdAsync(int id)
        {
            return await this.context.TodoList.FindAsync(id);
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            _ = this.context.TodoList.Add(todoList);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task UpdateTodoListAsync(TodoList updatedtodoList)
        {
            _ = this.context.TodoList.Update(updatedtodoList);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task DeleteTodoListAsync(int id)
        {
            var todoList = await this.context.TodoList.FindAsync(id);
            if (todoList != null)
            {
                _ = this.context.TodoList.Remove(todoList);
                _ = await this.context.SaveChangesAsync();
            }
        }
    }
}
