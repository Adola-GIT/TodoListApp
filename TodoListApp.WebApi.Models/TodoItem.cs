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

        public ICollection<Comment>? Comments { get; }
    }
}
