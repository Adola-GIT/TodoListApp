using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ICommentsDatabaseService commentsDatabaseService;

    public CommentsController(ICommentsDatabaseService commentsDatabaseService)
    {
        this.commentsDatabaseService = commentsDatabaseService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var comments = await this.commentsDatabaseService.GetCommentsAsync();

        return this.Ok(comments);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var comment = await this.commentsDatabaseService.GetCommentByIdAsync(id);

        return this.Ok(comment);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Comment comment)
    {
        await this.commentsDatabaseService.AddCommentAsync(comment);

        return this.Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Comment comment)
    {
        if (id != comment.Id)
        {
            return this.BadRequest();
        }

        await this.commentsDatabaseService.UpdateCommentAsync(comment);

        return this.Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.commentsDatabaseService.DeleteCommentAsync(id);

        return this.Ok();
    }
}
