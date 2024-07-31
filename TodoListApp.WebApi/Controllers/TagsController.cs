using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagsService tagService;

        public TagsController(ITagsService tagService)
        {
            this.tagService = tagService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? searchName)
        {
            var tags = await this.tagService.GetTagsAsync(searchName);

            return this.Ok(tags);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var tag = await this.tagService.GetTagByIdAsync(id);

            return this.Ok(tag);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Tag tag)
        {
            await this.tagService.AddTagAsync(tag);

            return this.Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Tag tag)
        {
            if (id != tag.Id)
            {
                return this.BadRequest();
            }

            await this.tagService.UpdateTagAsync(tag);

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.tagService.DeleteTagAsync(id);

            return this.Ok();
        }
    }
}
