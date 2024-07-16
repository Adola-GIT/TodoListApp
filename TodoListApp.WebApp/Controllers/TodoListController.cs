using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.WebApi;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.Controllers
{
    public class TodoListController : Controller
    {
        private readonly TodoListWebApiService _todoListService;

        public TodoListController(TodoListWebApiService todoListService)
        {
            this._todoListService = todoListService;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index()
        {
            var todoLists = await this._todoListService.GetTodoListsAsync();
            return this.View(todoLists);
        }

        // US02: Add a new to-do list
        public IActionResult Add()
        {
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(TodoList newList)
        {
            if (this.ModelState.IsValid)
            {
                await this._todoListService.AddTodoListAsync(newList);
                return this.RedirectToAction(nameof(Index));
            }
            return this.View(newList);
        }

        // US03: Delete a to-do list
#pragma warning disable S6967 // ModelState.IsValid should be called in controller actions
        public async Task<IActionResult> Delete(int id)
#pragma warning restore S6967 // ModelState.IsValid should be called in controller actions
        {
            await this._todoListService.DeleteTodoListAsync(id);
            return this.RedirectToAction(nameof(Index));
        }

        // US04: Edit a to-do list
#pragma warning disable S6967 // ModelState.IsValid should be called in controller actions
        public async Task<IActionResult> Edit(int id)
#pragma warning restore S6967 // ModelState.IsValid should be called in controller actions
        {
            var todoLists = await this._todoListService.GetTodoListsAsync();
#pragma warning disable S6602 // "Find" method should be used instead of the "FirstOrDefault" extension
            var list = todoLists.FirstOrDefault(t => t.Id == id);
#pragma warning restore S6602 // "Find" method should be used instead of the "FirstOrDefault" extension
            if (list == null)
            {
                return this.NotFound();
            }
            return this.View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoList updatedList)
        {
            if (this.ModelState.IsValid)
            {
                await this._todoListService.UpdateTodoListAsync(updatedList);
                return this.RedirectToAction(nameof(Index));
            }
            return this.View(updatedList);
        }
    }
}
