using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListItemsController : ControllerBase
    {
        public readonly ITodoListItemDatabaseService _todoListItemService;

        public TodoListItemsController(ITodoListItemDatabaseService todoListItemService)
        {
            this._todoListItemService = todoListItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodoListItems([FromQuery] int listId, [FromQuery] string? searchTitle)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var todoListItems = await this._todoListItemService.GetTodoListItemsAsync(listId, searchTitle);
            return this.Ok(todoListItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodoListItemById(int id)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var todoListItem = await this._todoListItemService.GetTodoListItemByIdAsync(id);

            var todoListDtos = new TodoItemDto();

            if (todoListItem is not null &&
                todoListItem.TodoList is not null)
            {
                todoListDtos = new TodoItemDto
                {
                    Id = todoListItem.Id,
                    Title = todoListItem.Title,
                    IsCompleted = todoListItem.IsCompleted,
                    TodoList = new TodoListDto
                    {
                        Id = todoListItem.TodoList.Id
                    },
                    Comments = todoListItem.Comments?.Select(x => new CommentDto
                    {
                        Id = x.Id,
                        Text = x.Text,
                        TodoListId = todoListItem.Id
                    }).ToList()
                };
            }

            return this.Ok(todoListDtos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodoListItem([FromBody] TodoItem todoItem)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this._todoListItemService.AddTodoListItemAsync(todoItem);

            return this.Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoItem(int id, [FromBody] TodoItem todoItem)
        {
            if (id != todoItem.Id || !this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            await this._todoListItemService.UpdateTodoListItemAsync(todoItem);

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoItem(int id)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }
            await this._todoListItemService.DeleteTodoListItemAsync(id);

            return this.NoContent();
        }
    }
}


