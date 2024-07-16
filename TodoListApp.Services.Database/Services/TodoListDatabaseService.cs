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
            return await this.context.TodoList.FindAsync(id);
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            this.context.TodoList.Add(todoList);
            await context.SaveChangesAsync();
        }

        public async Task UpdateTodoListAsync(TodoList todoList)
        {
            context.Entry(todoList).State = EntityState.Modified;
            await context.SaveChangesAsync();
        }

        public async Task DeleteTodoListAsync(int id)
        {
            var todoList = await this.context.TodoList.FindAsync(id);
            if (todoList != null)
            {
                this.context.TodoList.Remove(todoList);
                await context.SaveChangesAsync();
            }
        }

        public async Task AddTodoItemAsync(TodoItem todoItem)
        {
            this.context.TodoItem.Add(todoItem);
            await context.SaveChangesAsync();
        }

        public async Task<bool> UpdateTodoItemAsync(TodoItem todoItem)
        {
            this.context.Entry(todoItem).State = EntityState.Modified;
            try
            {
                await this.context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!this.TodoItemExists(todoItem.Id))
                {
                    return false;
                }

                throw;
            }
        }

        public async Task<bool> DeleteTodoItemAsync(int id)
        {
            var todoItem = await this.context.TodoList.FindAsync(id);
            if (todoItem != null)
            {
                this.context.TodoList.Remove(todoItem);
                await this.context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public void Add(TodoItem todoItem)
        {
            this.context.TodoItem.Add(todoItem);
            this.context.SaveChanges();
        }

        public bool UpdateTodoListAsync(TodoItem todoItem)
        {
            this.context.Entry(todoItem).State = EntityState.Modified;
            try
            {
                this.context.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!this.TodoItemExists(todoItem.Id))
                {
                    return false;
                }

                throw;
            }
        }

        private bool TodoItemExists(int id)
        {
            return this.context.TodoItem.Any(e => e.Id == id);
        }

        public void AddTodoItem(TodoItem todoItem)
        {
            ArgumentNullException.ThrowIfNull(todoItem);

            this.context.TodoItem.Add(todoItem);
            this.context.SaveChanges();
        }
    }
}
