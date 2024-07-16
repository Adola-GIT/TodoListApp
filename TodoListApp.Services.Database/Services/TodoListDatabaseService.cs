using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.WebApi;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class TodoListDatabaseService : ITodoListServiceWebAPI
    {
        private readonly TodoListDbContext context;

        public TodoListDatabaseService(TodoListDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            this.context = context;
        }

        public async Task<List<TodoList>> GetTodoListsAsync()
        {
            return await this.context.TodoList.ToListAsync();
        }

        public async Task<TodoList> GetTodoListByIdAsync(int id)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await this.context.TodoList.FindAsync(id);
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            _ = this.context.TodoList.Add(todoList);
            _ = await this.context.SaveChangesAsync();
        }

#pragma warning disable S4136 // Method overloads should be grouped together
        public async Task UpdateTodoListAsync(TodoList todoList)
#pragma warning restore S4136 // Method overloads should be grouped together
        {
            this.context.Entry(todoList).State = EntityState.Modified;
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

        public async Task AddTodoItemAsync(TodoItem todoItem)
        {
            _ = this.context.TodoItem.Add(todoItem);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task<bool> UpdateTodoItemAsync(TodoItem todoItem)
        {
            this.context.Entry(todoItem).State = EntityState.Modified;
            try
            {
                _ = await this.context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
#pragma warning disable CA1062 // Validate arguments of public methods
                if (!this.TodoItemExists(todoItem.Id))
                {
                    return false;
                }
#pragma warning restore CA1062 // Validate arguments of public methods

                throw;
            }
        }

        public async Task<bool> DeleteTodoItemAsync(int id)
        {
            var todoItem = await this.context.TodoList.FindAsync(id);
            if (todoItem != null)
            {
                _ = this.context.TodoList.Remove(todoItem);
                _ = await this.context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public void Add(TodoItem todoItem)
        {
            _ = this.context.TodoItem.Add(todoItem);
            _ = this.context.SaveChanges();
        }

        public bool UpdateTodoListAsync(TodoItem todoItem)
        {
            this.context.Entry(todoItem).State = EntityState.Modified;
            try
            {
                _ = this.context.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
#pragma warning disable CA1062 // Validate arguments of public methods
                if (!this.TodoItemExists(todoItem.Id))
                {
                    return false;
                }
#pragma warning restore CA1062 // Validate arguments of public methods

                throw;
            }
        }

        private bool TodoItemExists(int id)
        {
            return this.context.TodoItem.Any(e => e.Id == id);
        }

#pragma warning disable SA1202 // Elements should be ordered by access
        public void AddTodoItem(TodoItem todoItem)
#pragma warning restore SA1202 // Elements should be ordered by access
        {
            ArgumentNullException.ThrowIfNull(todoItem);

            _ = this.context.TodoItem.Add(todoItem);
            _ = this.context.SaveChanges();
        }
    }
}
