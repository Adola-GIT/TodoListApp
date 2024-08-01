using System.ComponentModel.DataAnnotations.Schema;
using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.WebApp.Models;

[NotMapped]
public class TodoListItemViewModel
{
    public TodoItemDto? TodoItem { get; set; }
    public IEnumerable<CommentDto>? Comments { get; set; }
    public string? Text { get; set; }
}
