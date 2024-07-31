using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListItemsController : ControllerBase
    {
        public readonly ITodoListItemService _todoListItemService;

        public TodoListItemsController(ITodoListItemService todoListItemService)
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
            return this.Ok(todoListItem);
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

        //[HttpPost("{listId}/items")]
        //public async Task<IActionResult> AddItemToTodoList(int listId, [FromBody] TodoItem todoItem)
        //{
        //    if (!this.ModelState.IsValid)
        //    {
        //        return this.BadRequest(this.ModelState);
        //    }

        //    var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
        //    if (listExists == null)
        //    {
        //        return this.NotFound();
        //    }

        //    todoItem.ListId = listId;
        //    await this._todoListItemService.AddTodoListItemAsync(todoItem);

        //    return this.CreatedAtAction(nameof(TodoItem), new { id = todoItem.Id }, todoItem);
        //}

        //[HttpPut("{listId}/items/{itemId}")]
        //public async Task<IActionResult> UpdateItemInTodoList(int listId, int itemId, [FromBody] TodoItem todoItem)
        //{
        //    if (itemId != todoItem.Id || !this.ModelState.IsValid)
        //    {
        //        return this.BadRequest();
        //    }

        //    var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
        //    if (listExists == null)
        //    {
        //        return this.NotFound();
        //    }

        //    await this._todoListItemService.UpdateTodoListItemAsync(todoItem);

        //    return this.NoContent();
        //}

        //[HttpDelete("{listId}/items/{itemId}")]
        //public async Task<IActionResult> DeleteItemFromTodoList(int listId, int itemId)
        //{
        //    if (!this.ModelState.IsValid)
        //    {
        //        return this.BadRequest(this.ModelState);
        //    }
        //    var listExists = await this._todoListItemService.GetTodoListItemByIdAsync(listId);
        //    if (listExists == null)
        //    {
        //        return this.NotFound();
        //    }

        //    await this._todoListItemService.DeleteTodoListItemAsync(itemId);
        //    return this.NoContent();
        //}
    }
}


