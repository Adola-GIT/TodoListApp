using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services;
public class TagsDatabaseService : ITagsService
{
    private readonly TodoListDbContext context;

    public TagsDatabaseService(TodoListDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.context = context;
    }

    public async Task<List<Tag>?> GetTagsAsync(string? searchName = null)
    {
        var query = this.context.Tags.AsQueryable();

        if (!string.IsNullOrEmpty(searchName))
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            query = query.Where(x => x.Name.Contains(searchName));
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        return await query.ToListAsync();
    }

    public async Task<Tag?> GetTagByIdAsync(int id)
    {
        return await this.context.Tags.FindAsync(id);
    }

    public async Task AddTagAsync(Tag tag)
    {
        _ = this.context.Tags.Add(tag);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task UpdateTagAsync(Tag updatedTag)
    {
        _ = this.context.Tags.Update(updatedTag);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteTagAsync(int id)
    {
        var tag = await this.context.Tags.FindAsync(id);

        if (tag is not null)
        {
            _ = this.context.Tags.Remove(tag);
            _ = await this.context.SaveChangesAsync();
        }
    }
}
