namespace TodoListApp.WebApi.Models
{
    public class TodoList
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public List<TodoItem>? Items { get; set; }
    }
}
