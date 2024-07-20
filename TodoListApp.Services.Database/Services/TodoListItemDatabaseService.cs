using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class TodoListItemDatabaseService : ITodoListItemService
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#pragma warning disable S3459 // Unassigned members should be removed
        private readonly TodoListDbContext context;
#pragma warning restore S3459 // Unassigned members should be removed
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId)
        {
            var todoItems = await this.context.TodoItem.ToListAsync();
            return todoItems.Where(i => i.TodoListId == todoListId).ToList();
        }

        public async Task<TodoItem?> GetTodoListItemByIdAsync(int id)
        {
            return await this.context.TodoItem.FindAsync(id);
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            _ = this.context.TodoItem.Add(todoListItem);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
            _ = this.context.TodoItem.Update(todoListItem);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
            var todoItem = await this.context.TodoList.FindAsync(id);
            if (todoItem != null)
            {
                _ = this.context.TodoList.Remove(todoItem);
                _ = await this.context.SaveChangesAsync();
            }
        }
    }
}
