using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListsController : ControllerBase
    {
        public readonly ITodoListService _todoListService;

        public TodoListsController(ITodoListService todoListService)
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

        [HttpPut("{id}")]
        public IActionResult EditTodoList(int id, [FromBody] TodoList UpdatetodoList)
        {
            if (id != UpdatetodoList.Id)
            {
                return this.BadRequest("TodoList ID mismatch");
            }

            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            return this.NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoList(int id)
        {
            var todoList = await this._todoListService.GetTodoListByIdAsync(id);
            if (todoList == null)
            {
                return this.NotFound();
            }

            await this._todoListService.DeleteTodoListAsync(id);
            return this.NoContent();
        }
    }
}
