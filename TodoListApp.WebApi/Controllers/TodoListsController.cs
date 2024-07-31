using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListsController : ControllerBase
    {
        public readonly ITodoListDatabaseService todoListDatabaseService;

        public TodoListsController(ITodoListDatabaseService todoListService)
        {
            this.todoListDatabaseService = todoListService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodoLists([FromQuery] string? searchName)
        {
            var todoLists = await this.todoListDatabaseService.GetTodoListsAsync(searchName);

            var todoListDtos = todoLists?.Select(todoList => new TodoListDto
            {
                Id = todoList.Id,
                Name = todoList.Name,
                UserId = todoList.UserId
            }).ToList();

            return this.Ok(todoListDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodoList(int id)
        {
            var todoList = await this.todoListDatabaseService.GetTodoListByIdAsync(id);

            if (todoList == null)
            {
                return this.NotFound();
            }

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var todoListDtos = new TodoListDto
            {
                Id = todoList.Id,
                Name = todoList.Name,
                UserId = todoList.UserId,
                Tags = todoList.TodoListTags?.Select(x => new TagDto
                {
                    Id = x.Tag.Id,
                    Name = x.Tag.Name,
                }).ToList()
            };
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            return this.Ok(todoListDtos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodoList([FromBody] TodoList todoList)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this.todoListDatabaseService.AddTodoListAsync(todoList);

            return this.Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditTodoListAsync(int id, [FromBody] TodoList UpdatetodoList)
        {
            if (id != UpdatetodoList.Id)
            {
                return this.BadRequest("TodoList ID mismatch");
            }

            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this.todoListDatabaseService.UpdateTodoListAsync(UpdatetodoList);

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoList(int id)
        {
            var todoList = await this.todoListDatabaseService.GetTodoListByIdAsync(id);
            if (todoList == null)
            {
                return this.NotFound();
            }

            await this.todoListDatabaseService.DeleteTodoListAsync(id);
            return this.Ok();
        }
    }
}
