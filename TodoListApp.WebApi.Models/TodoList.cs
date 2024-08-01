// encapsulates all the necessary information about a to-do list.

namespace TodoListApp.WebApi.Models
{
    public class TodoList
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? UserId { get; set; }

        public ICollection<TodoItem>? Items { get; }

        public ICollection<TodoListTag>? TodoListTags { get; set; }
    }
}
