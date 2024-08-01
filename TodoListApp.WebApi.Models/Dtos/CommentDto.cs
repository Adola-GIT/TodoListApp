namespace TodoListApp.WebApi.Models.Dtos;
public class CommentDto
{
    public int Id { get; set; }

    public string? Text { get; set; }

    public int TodoListId { get; set; }
}
