using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Dtos;
using TodoListApp.WebApp.Models;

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
        public async Task<IActionResult> Index(int id, string? searchTitle, int pageIndex = 1)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(new PaginatedList<TodoItem>(new List<TodoItem>(), 0, pageIndex, 1));
            }

            var todoItems = await this.todoListItemService.GetTodoListItemsAsync(id, searchTitle);
            if (todoItems != null)
            {
                var paginatedList = await PaginatedList<TodoItem>.CreateAsync(todoItems, pageIndex, 1);
                return this.View(paginatedList);
            }

            return this.View(new PaginatedList<TodoItem>(new List<TodoItem>(), 0, pageIndex, 1));
        }

        public async Task<IActionResult> Details(int id, int listId)
        {
            if (this.ModelState.IsValid)
            {
                var todoItem = await this.todoListItemService.GetTodoListItemByIdAsync(id);

#pragma warning disable CS8601 // Possible null reference assignment.
                var viewModel = new TodoListItemViewModel
                {
                    TodoItem = todoItem,
                    Comments = todoItem?.Comments
                };
#pragma warning restore CS8601 // Possible null reference assignment.

                return this.View(viewModel);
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
            var todoItem = new TodoItemDto();
            if (this.ModelState.IsValid)
            {
                todoItem = await this.todoListItemService.GetTodoListItemByIdAsync(id);
            }

            if (todoItem == null)
            {
                return this.NotFound();
            }

            var viewModel = new TodoListItemViewModel
            {
                TodoItem = todoItem
            };


            return this.View(viewModel);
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
