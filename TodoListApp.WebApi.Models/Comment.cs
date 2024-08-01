using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.WebApi.Models;
public class Comment
{
    public int Id { get; set; }

    public string? Text { get; set; }

    public int TodoItemId { get; set; }

    [NotMapped]
    public int TodoListId { get; set; }

    public TodoItem? TodoItem { get; }

}
