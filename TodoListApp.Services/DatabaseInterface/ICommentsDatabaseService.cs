using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.DatabaseInterface
{
    public interface ICommentsDatabaseService
    {
        Task<List<Comment>?> GetCommentsAsync();

        Task<Comment?> GetCommentByIdAsync(int id);

        Task AddCommentAsync(Comment comment);

        Task UpdateCommentAsync(Comment updatedComment);

        Task DeleteCommentAsync(int id);
    }
}
