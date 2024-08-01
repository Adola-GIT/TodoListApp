using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers
{
    [Authorize]
    public class TagsController : Controller
    {
        private readonly ITagsService tagService;

        public TagsController(ITagsService tagService)
        {
            this.tagService = tagService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchName, int pageIndex = 1)
        {
            var tags = await this.tagService.GetTagsAsync(searchName);

            if (tags != null)
            {
                var pageSize = 10;
                var paginatedList = await PaginatedList<Tag>.CreateAsync(tags, pageIndex, pageSize);
                return this.View(paginatedList);
            }

            return this.View(new PaginatedList<Tag>(new List<Tag>(), 0, pageIndex, 10));
        }

        public async Task<IActionResult> Details(int id)
        {
            var tag = new Tag();

            if (this.ModelState.IsValid)
            {
                tag = await this.tagService.GetTagByIdAsync(id);
            }

            return this.View(tag);
        }

        public IActionResult Create()
        {
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Tag tag)
        {
            if (this.ModelState.IsValid)
            {
                await this.tagService.AddTagAsync(tag);
            }

            return this.RedirectToAction(nameof(Index));
        }

#pragma warning disable S4144 // Methods should not have identical implementations
        public async Task<IActionResult> Edit(int id)
#pragma warning restore S4144 // Methods should not have identical implementations
        {
            var tag = new Tag();

            if (this.ModelState.IsValid)
            {
                tag = await this.tagService.GetTagByIdAsync(id);
            }

            return this.View(tag);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Tag tag)
        {
            if (this.ModelState.IsValid)
            {
                await this.tagService.UpdateTagAsync(tag);
            }

            return this.RedirectToAction(nameof(Details), new RouteValueDictionary(
               new { controller = "Tags", action = "Details", Id = tag.Id }));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (this.ModelState.IsValid)
            {
                await this.tagService.DeleteTagAsync(id);
            }

            return this.RedirectToAction(nameof(Index));
        }
    }
}
