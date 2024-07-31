using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services
{
    public class AssignedTodoListDataBaseService : IAssignedTodoListDatabaseService
    {
        private readonly TodoListDbContext context;

        public AssignedTodoListDataBaseService(TodoListDbContext context)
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
            return await this.context.TodoLists.Include(tl => tl.TodoListTags)
                                               .ThenInclude(tlt => tlt.Tag)
                                               .FirstOrDefaultAsync(tl => tl.Id == id);
        }

        public async Task<List<TodoList>> GetTodoListsAsync(string? userId, string? searchName)
        {
            var query = this.context.TodoLists
                .Where(tl => tl.UserId == userId)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(tl => tl.Name.Contains(searchName));
            }

            return await query.Include(tl => tl.TodoListTags)
                              .ThenInclude(tlt => tlt.Tag)
                              .ToListAsync();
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

            this.context.TodoListTags.RemoveRange(todoList.TodoListTags);
            _ = await this.context.SaveChangesAsync();

            todoList.TodoListTags = updatedtodoList?.TodoListTags;

            _ = this.context.TodoLists.Update(todoList);
            _ = await this.context.SaveChangesAsync();
        }
    }
}
