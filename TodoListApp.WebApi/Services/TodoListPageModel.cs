using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services
{
    public class TodoListPageModel : PageModel
    {
        private readonly TodoListWebApiService _todoListService;

        public TodoListPageModel(TodoListWebApiService todoListService)
        {
            this._todoListService = todoListService;
        }

        public List<TodoList> TodoLists { get; set; }

        public async Task OnGetAsync()
        {
            TodoLists = await _todoListService.GetTodoListsAsync();
        }
    }
}

