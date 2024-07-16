using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string? Title { get; set; }

        public bool IsCompleted { get; set; }

        public int TodoListId { get; set; }

        public TodoList? TodoList { get; set; }

        public int ListId { get; set; }
    }

    public class TodoList
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public List<TodoItem>? Items { get; set; }
    }
}
