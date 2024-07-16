using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using ITodoListServiceWebAPI = TodoListApp.Services.WebApi.ITodoListServiceWebAPI;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListsController : ControllerBase
    {
        public readonly ITodoListServiceWebAPI _todoListService;

        public TodoListsController(ITodoListServiceWebAPI todoListService)
        {
            this._todoListService = todoListService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodoLists()
        {
            var todoLists = await this._todoListService.GetTodoListsAsync();
            return this.Ok(todoLists);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodoList(int id)
        {
            var todoList = await this._todoListService.GetTodoListByIdAsync(id);
            if (todoList == null)
            {
                return this.NotFound();
            }
            return this.Ok(todoList);
        }

        [HttpPost("TodoList")]
        public async Task<IActionResult> CreateTodoList([FromBody] TodoList todoList)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this._todoListService.AddTodoListAsync(todoList);

            return this.CreatedAtAction(nameof(GetTodoList), new { id = todoList.Id }, todoList);
        }

        [HttpPost("TodoListItem")]
        public async Task<IActionResult> CreateTodoListItem([FromBody] TodoItem todoItem)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this._todoListService.AddTodoItemAsync(todoItem);

            return this.CreatedAtAction(nameof(GetTodoList), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoItem(int id, [FromBody] TodoItem todoItem)
        {
            if (id != todoItem.Id || !this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var updated = await this._todoListService.UpdateTodoItemAsync(todoItem);
            if (!updated)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoItem(int id)
        {
            var deleted = await this._todoListService.DeleteTodoItemAsync(id);
            if (!deleted)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        [HttpPost("{listId}/items")]
        public async Task<IActionResult> AddItemToTodoList(int listId, [FromBody] TodoItem todoItem)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var listExists = await this._todoListService.GetTodoListByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            todoItem.ListId = listId;
            await this._todoListService.AddTodoItemAsync(todoItem);

            return this.CreatedAtAction(nameof(GetTodoList), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{listId}/items/{itemId}")]
        public async Task<IActionResult> UpdateItemInTodoList(int listId, int itemId, [FromBody] TodoItem todoItem)
        {
            if (itemId != todoItem.Id || !this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var listExists = await this._todoListService.GetTodoListByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            var updated = await this._todoListService.UpdateTodoItemAsync(todoItem);
            if (!updated)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        [HttpDelete("{listId}/items/{itemId}")]
        public async Task<IActionResult> DeleteItemFromTodoList(int listId, int itemId)
        {
            var listExists = await this._todoListService.GetTodoListByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            var deleted = await this._todoListService.DeleteTodoItemAsync(itemId);
            if (!deleted)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }
    }
}
