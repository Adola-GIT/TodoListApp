using TodoListApp.WebApi.Models;

namespace TodoListApp.Services
{
    public interface ITagsService
    {
        Task<List<Tag>?> GetTagsAsync(string? searchName = null);

        Task<Tag?> GetTagByIdAsync(int id);

        Task AddTagAsync(Tag tag);

        Task UpdateTagAsync(Tag updatedTag);

        Task DeleteTagAsync(int id);
    }
}
