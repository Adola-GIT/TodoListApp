using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class TodoListDatabaseService : ITodoListDatabaseService
    {
        private readonly TodoListDbContext context;

        public TodoListDatabaseService(TodoListDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            this.context = context;
        }

        public async Task AddTodoListAsync(TodoList todoList)
        {
            _ = this.context.TodoLists.Add(todoList);
            _ = await this.context.SaveChangesAsync();
        }

        public async Task DeleteTodoListAsync(int id)
        {
            var todoList = await this.context.TodoLists.FindAsync(id);
            if (todoList != null)
            {
                _ = this.context.TodoLists.Remove(todoList);
                _ = await this.context.SaveChangesAsync();
            }
        }

        public async Task<TodoList?> GetTodoListByIdAsync(int id)
        {
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
            return await this.context.TodoLists
                           .Include(tl => tl.TodoListTags)
                           .ThenInclude(tlt => tlt.Tag)
                           .FirstOrDefaultAsync(tl => tl.Id == id);
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        }

        public async Task<List<TodoList>?> GetTodoListsAsync(string? searchName)
        {
            var query = this.context.TodoLists.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                query = query.Where(x => x.Name.Contains(searchName));
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            }

#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
            return await query
                        .Include(tl => tl.TodoListTags)
                        .ThenInclude(tlt => tlt.Tag)
                        .ToListAsync();
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        }

        public async Task UpdateTodoListAsync(TodoList updatedtodoList)
        {
            var todoList = await this.context.TodoLists
                .Include(tl => tl.TodoListTags)
                .FirstOrDefaultAsync(tl => tl.Id == updatedtodoList.Id);

            if (todoList == null)
            {
                throw new KeyNotFoundException("TodoList not found");
            }

#pragma warning disable CS8604 // Possible null reference argument.
            this.context.TodoListTags.RemoveRange(todoList.TodoListTags);
#pragma warning restore CS8604 // Possible null reference argument.
            _ = await this.context.SaveChangesAsync();

            todoList.Name = updatedtodoList?.Name;
            todoList.TodoListTags = updatedtodoList?.TodoListTags;

            _ = this.context.TodoLists.Update(todoList);
            _ = await this.context.SaveChangesAsync();
        }
    }
}
