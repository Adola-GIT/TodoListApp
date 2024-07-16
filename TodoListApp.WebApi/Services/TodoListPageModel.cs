using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services
{
    public class TodoListPageModel : PageModel
    {
        private readonly TodoListWebApiService _todoListService;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public TodoListPageModel(TodoListWebApiService todoListService)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        {
            this._todoListService = todoListService;
        }

        public List<TodoList> TodoLists { get; set; }

        public async Task OnGetAsync()
        {
            this.TodoLists = await this._todoListService.GetTodoListsAsync();
        }
    }
}

