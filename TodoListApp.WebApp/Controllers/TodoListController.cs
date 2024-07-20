using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.Controllers
{
    [Authorize]
    public class TodoListController : Controller
    {
        private readonly ITodoListService todoListService;

        public TodoListController(ITodoListService todoListService)
        {
            this.todoListService = todoListService;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index()
        {
            var todoLists = await this.todoListService.GetTodoListsAsync();
            return this.View(todoLists);
        }

        public async Task<IActionResult> GetById(int id)
        {
            if (this.ModelState.IsValid)
            {
                var todoList = await this.todoListService.GetTodoListByIdAsync(id);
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
        public async Task<IActionResult> Add(TodoList newList)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListService.AddTodoListAsync(newList);
            }

            return this.RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoList updatedList)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListService.UpdateTodoListAsync(updatedList);
                return this.RedirectToAction(nameof(GetById), updatedList.Id);
            }

            return this.RedirectToAction(nameof(GetById), updatedList.Id);
        }

        // US03: Delete a to-do list
        public async Task<IActionResult> Delete(int id)
        {
            if (this.ModelState.IsValid)
            {
                await this.todoListService.DeleteTodoListAsync(id);
            }

            return this.RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await this.HttpContext.SignOutAsync();
            return this.RedirectToAction(nameof(Index));
        }
    }
}
