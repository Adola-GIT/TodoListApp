using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.Controllers
{
    public class TodoListItemController : Controller
    {
        private readonly ITodoListItemService todoListItemService;

        public TodoListItemController(ITodoListItemService todoListItemService)
        {
            this.todoListItemService = todoListItemService;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index(int id, string? searchTitle)
        {
            var todoLists = new List<TodoItem>();
            if (this.ModelState.IsValid)
            {
                todoLists = await this.todoListItemService.GetTodoListItemsAsync(id, searchTitle);
                return this.View(todoLists);
            }

            return this.View(todoLists);
        }

        public async Task<IActionResult> Details(int id, int listId)
        {
            if (this.ModelState.IsValid)
            {
                var todoItem = await this.todoListItemService.GetTodoListItemByIdAsync(id);
                return this.View(todoItem);
            }

            return this.RedirectToAction(nameof(Index), new RouteValueDictionary(
                new { controller = "TodoListItem", action = "Index", Id = listId }));
        }

        // US02: Add a new to-do list
        public IActionResult Add()
        {
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(TodoItem newItem)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListItemService.AddTodoListItemAsync(newItem);
            }

            return this.RedirectToAction(nameof(Index), new RouteValueDictionary(
                new { controller = "TodoListItem", action = "Index", Id = newItem.TodoListId }));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var todoItem = new TodoItem();
            if (this.ModelState.IsValid)
            {
                todoItem = await this.todoListItemService.GetTodoListItemByIdAsync(id);
            }

            if (todoItem == null)
            {
                return this.NotFound();
            }

            return this.View(todoItem);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoItem updatedItem)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListItemService.UpdateTodoListItemAsync(updatedItem);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
                new { controller = "TodoListItem", action = "Index", Id = updatedItem.Id, ListId = updatedItem.TodoListId }));
        }

        public async Task<IActionResult> Delete(int listId, int id)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListItemService.DeleteTodoListItemAsync(id);
            }

            return this.RedirectToAction(nameof(Index), new RouteValueDictionary(
                new { controller = "TodoListItem", action = "Index", Id = listId }));
        }
    }
}
