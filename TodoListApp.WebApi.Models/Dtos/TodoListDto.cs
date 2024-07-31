namespace TodoListApp.WebApi.Models.Dtos;
public class TodoListDto
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? UserId { get; set; }

    public List<TodoItemDto>? Items { get; set; } = new List<TodoItemDto>();

    public List<TagDto>? Tags { get; set; } = new List<TagDto>();
}
