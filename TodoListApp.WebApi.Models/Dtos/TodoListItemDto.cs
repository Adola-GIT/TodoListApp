namespace TodoListApp.WebApi.Models.Dtos;
public class TodoItemDto
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public bool IsCompleted { get; set; }

    public TodoListDto? TodoList { get; set; }

    public List<CommentDto>? Comments { get; set; }
}
