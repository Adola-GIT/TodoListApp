using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database.Services;
public class CommentsDatabaseService : ICommentsDatabaseService
{
    private readonly TodoListDbContext context;

    public CommentsDatabaseService(TodoListDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.context = context;
    }

    public async Task<List<Comment>?> GetCommentsAsync()
        => await this.context.Comments.AsQueryable().ToListAsync();

    public async Task<Comment?> GetCommentByIdAsync(int id)
        => await this.context.Comments.FindAsync(id);

    public async Task AddCommentAsync(Comment comment)
    {
        _ = this.context.Comments.Add(comment);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task UpdateCommentAsync(Comment updatedComment)
    {
        _ = this.context.Comments.Update(updatedComment);
        _ = await this.context.SaveChangesAsync();
    }

    public async Task DeleteCommentAsync(int id)
    {
        var tag = await this.context.Comments.FindAsync(id);

        if (tag is not null)
        {
            _ = this.context.Comments.Remove(tag);
            _ = await this.context.SaveChangesAsync();
        }
    }
}
