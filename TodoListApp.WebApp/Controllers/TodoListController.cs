//class is crucial for managing to-do lists from the web application's user interface.

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Dtos;
using TodoListApp.WebApi.Models.Results;
using TodoListApp.WebApp.Areas.Identity.Data;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers
{
    [Authorize]
    public class TodoListController : Controller
    {
        private readonly ITodoListService todoListService;
        private readonly ITagsService tagsService;
        private readonly UserManager<TodoListUser> userManager;

        public TodoListController(ITodoListService todoListService,
                                  ITagsService tagsService,
                                  UserManager<TodoListUser> userManager)
        {
            this.todoListService = todoListService;
            this.tagsService = tagsService;
            this.userManager = userManager;
        }

        // US01: View a list of to-do lists
        public async Task<IActionResult> Index(string? searchName, int pageIndex = 1)
        {
            if (this.ModelState.IsValid)
            {
                var todoLists = await this.todoListService.GetTodoListsAsync(searchName);

                if (todoLists is not null)
                {
                    var paginatedList = await PaginatedList<TodoList>.CreateAsync(todoLists, pageIndex, 1);
                    return this.View(paginatedList);
                }
            }

            return this.View();
        }

        public async Task<IActionResult> Details(int id)
        {
            if (this.ModelState.IsValid)
            {
                var todoList = await this.todoListService.GetTodoListByIdAsync(id);
                return this.View(todoList);
            }

            return this.RedirectToAction(nameof(Index));
        }

        // US02: Add a new to-do list
        public async Task<IActionResult> AddAsync()
        {
            var userId = this.userManager.GetUserId(this.User);
            var tags = await this.tagsService.GetTagsAsync();

            var model = new TodoListViewModel
            {
                UserId = userId,
                AvailableTags = tags?.Select(x => new TagDto
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToList()
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(TodoListViewModel todoListViewModel)
        {
            if (this.ModelState.IsValid)
            {
                var todoList = new TodoList
                {
                    UserId = todoListViewModel?.UserId,
                    Name = todoListViewModel?.Name,
                    TodoListTags = todoListViewModel?.SelectedTagIds?.Select(tagId =>
                                    new TodoListTag
                                    {
                                        TagId = tagId
                                    }).ToList()
                };

                await this.todoListService.AddTodoListAsync(todoList);
                return this.RedirectToAction(nameof(Index));
            }

            var tags = await this.tagsService.GetTagsAsync();

            todoListViewModel.AvailableTags = tags?.Select(x => new TagDto
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return this.View(todoListViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoListViewModel updatedList)
        {
            if (this.ModelState.IsValid)
            {
#pragma warning disable S2589 // Boolean expressions should not be gratuitous
                var todoList = new TodoList
                {
                    Id = updatedList.Id,
                    UserId = updatedList?.UserId,
                    Name = updatedList?.Name,
                    TodoListTags = updatedList?.SelectedTagIds?.Select(tagId =>
                                    new TodoListTag
                                    {
                                        TagId = tagId
                                    }).ToList()
                };
#pragma warning restore S2589 // Boolean expressions should not be gratuitous

                await this.todoListService.UpdateTodoListAsync(todoList);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
                new { controller = "TodoList", action = "Details", Id = updatedList?.Id }));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var tags = await this.tagsService.GetTagsAsync();
            var todoList = new GetTodoListResult();

            if (this.ModelState.IsValid)
            {
                todoList = await this.todoListService.GetTodoListByIdAsync(id);
            }

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var model = new TodoListViewModel
            {
                Id = todoList.Id,
                UserId = todoList.UserId,
                Name = todoList.Name,
                AvailableTags = tags?.Select(x => new TagDto
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToList(),
                SelectedTagIds = todoList.Tags?.Select(t => t.Id).ToList() ?? new List<int>()
            };
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            return this.View("Edit", model);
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
