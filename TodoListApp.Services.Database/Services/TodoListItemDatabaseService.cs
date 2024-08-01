using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class TodoListItemDatabaseService : ITodoListItemDatabaseService
    {
        private readonly TodoListDbContext context;

        public TodoListItemDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        public async Task AddTodoListItemAsync(TodoItem todoListItem)
        {
            _ = this.context.TodoItems.Add(todoListItem);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task DeleteTodoListItemAsync(int id)
        {
            var todoItem = await this.context.TodoItems.FindAsync(id);
            if (todoItem != null)
            {
                _ = this.context.TodoItems.Remove(todoItem);
                _ = await this.context.SaveChangesAsync();
            }
        }

        public async Task<TodoItem?> GetTodoListItemByIdAsync(int id)
        {
            return await this.context.TodoItems
                        .Include(x => x.TodoList)
                        .Include(x => x.Comments)
                        .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId)
        {
            var todoItems = await this.context.TodoItems.ToListAsync();
            return todoItems.Where(i => i.TodoListId == todoListId).ToList();
        }

        public async Task<List<TodoItem>?> GetTodoListItemsAsync(int todoListId, string? searchTitle)
        {
            var query = this.context.TodoItems.Where(x => x.TodoListId == todoListId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                query = query.Where(x => x.Title.Contains(searchTitle));
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            }

            return await query.ToListAsync();
        }

        public async Task UpdateTodoListItemAsync(TodoItem todoListItem)
        {
            _ = this.context.TodoItems.Update(todoListItem);
            _ = await this.context.SaveChangesAsync();
        }
    }
}
