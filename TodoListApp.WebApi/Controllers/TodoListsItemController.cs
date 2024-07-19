using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListsItemController : ControllerBase
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public readonly ITodoListItemService _todoListItemService;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.


        [HttpPost("TodoListItem")]
        public async Task<IActionResult> CreateTodoListItem([FromBody] TodoItem todoItem)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this._todoListItemService.AddTodoListItemAsync(todoItem);

            return this.CreatedAtAction(nameof(TodoItem), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoItem(int id, [FromBody] TodoItem todoItem)
        {
            if (id != todoItem.Id || !this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            await this._todoListItemService.UpdateTodoListItemAsync(todoItem);

            return this.NoContent();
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

        [HttpPost("{listId}/items")]
        public async Task<IActionResult> AddItemToTodoList(int listId, [FromBody] TodoItem todoItem)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            todoItem.ListId = listId;
            await this._todoListItemService.AddTodoListItemAsync(todoItem);

            return this.CreatedAtAction(nameof(TodoItem), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{listId}/items/{itemId}")]
        public async Task<IActionResult> UpdateItemInTodoList(int listId, int itemId, [FromBody] TodoItem todoItem)
        {
            if (itemId != todoItem.Id || !this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            await this._todoListItemService.UpdateTodoListItemAsync(todoItem);

            return this.NoContent();
        }

        [HttpDelete("{listId}/items/{itemId}")]
        public async Task<IActionResult> DeleteItemFromTodoList(int listId, int itemId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }
            var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
            if (listExists == null)
            {
                return this.NotFound();
            }

            await this._todoListItemService.DeleteTodoListItemAsync(itemId);
            return this.NoContent();
        }
    }
}


