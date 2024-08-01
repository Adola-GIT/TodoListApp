using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ICommentsDatabaseService commentsDatabaseService;

        public CommentsController(ICommentsDatabaseService commentsDatabaseService)
        {
            this.commentsDatabaseService = commentsDatabaseService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tags = await this.commentsDatabaseService.GetCommentsAsync();

            if (tags != null)
            {
                return this.View(tags);
            }

            return this.View();
        }

        public async Task<IActionResult> Details(int id)
        {
            var comment = new Comment();

            if (this.ModelState.IsValid)
            {
                comment = await this.commentsDatabaseService.GetCommentByIdAsync(id);
            }

            return this.View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Comment comment)
        {
            if (this.ModelState.IsValid)
            {
                await this.commentsDatabaseService.AddCommentAsync(comment);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
               new { controller = "TodoListItem", action = "Details", Id = comment.TodoItemId }));
        }

#pragma warning disable S4144 // Methods should not have identical implementations
        public async Task<IActionResult> Edit(int id)
#pragma warning restore S4144 // Methods should not have identical implementations
        {
            var comment = new Comment();

            if (this.ModelState.IsValid)
            {
                comment = await this.commentsDatabaseService.GetCommentByIdAsync(id);
            }

            return this.View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Comment comment)
        {
            if (this.ModelState.IsValid)
            {
                await this.commentsDatabaseService.UpdateCommentAsync(comment);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
              new { controller = "TodoListItem", action = "Details", Id = comment.TodoItemId }));
        }

        public async Task<IActionResult> Delete(int id, int itemId)
        {
            if (this.ModelState.IsValid)
            {
                await this.commentsDatabaseService.DeleteCommentAsync(id);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
              new { controller = "TodoListItem", action = "Details", Id = itemId }));
        }
    }
}
