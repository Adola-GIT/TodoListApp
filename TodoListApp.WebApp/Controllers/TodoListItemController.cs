using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.Controllers
{
    public class TodoListItemController : Controller
    {
        private readonly ITodoListService todoListService;

        public TodoListItemController(ITodoListService todoListService)
        {
            this.todoListService = todoListService;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index(int id)
        {
            var todoLists = await this.todoListService.GetTodoListItemsAsync(id);
            return this.View(todoLists);
        }
        public async Task<IActionResult> GetById(int id)
        {
            if (this.ModelState.IsValid)
            {
                var todoList = await this.todoListService.GetTodoListItemByIdAsync(id);
                return this.View(todoList);
            }

            return this.RedirectToAction(nameof(Index));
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
                await this.todoListService.AddTodoListItemAsync(newItem);
            }

            return this.RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoItem updatedItem)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListService.UpdateTodoListItemAsync(updatedItem);
            }

            return this.RedirectToAction(nameof(GetById), updatedItem.Id);
        }

        // US03: Delete a to-do list
        public async Task<IActionResult> Delete(int id)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListService.DeleteTodoListItemAsync(id);
            }

            return this.RedirectToAction(nameof(Index));
        }
    }
}
