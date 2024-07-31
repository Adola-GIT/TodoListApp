using System.ComponentModel.DataAnnotations.Schema;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.WebApp.Models;

[NotMapped]
public class TodoListViewModel
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? UserId { get; set; }

    public List<TagDto>? AvailableTags { get; set; }

    public IEnumerable<int>? SelectedTagIds { get; set; }
}
