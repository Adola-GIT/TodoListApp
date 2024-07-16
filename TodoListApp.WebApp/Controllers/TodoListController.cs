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
            _todoListService = todoListService;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index()
        {
            var todoLists = await _todoListService.GetTodoListsAsync();
            return View(todoLists);
        }

        // US02: Add a new to-do list
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(TodoList newList)
        {
            if (ModelState.IsValid)
            {
                await _todoListService.AddTodoListAsync(newList);
                return RedirectToAction(nameof(Index));
            }
            return View(newList);
        }

        // US03: Delete a to-do list
        public async Task<IActionResult> Delete(int id)
        {
            await _todoListService.DeleteTodoListAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // US04: Edit a to-do list
        public async Task<IActionResult> Edit(int id)
        {
            var todoLists = await _todoListService.GetTodoListsAsync();
            var list = todoLists.FirstOrDefault(t => t.Id == id);
            if (list == null)
            {
                return NotFound();
            }
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoList updatedList)
        {
            if (ModelState.IsValid)
            {
                await _todoListService.UpdateTodoListAsync(updatedList);
                return RedirectToAction(nameof(Index));
            }
            return View(updatedList);
        }
    }
}
