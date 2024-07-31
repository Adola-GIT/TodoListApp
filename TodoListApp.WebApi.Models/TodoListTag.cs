namespace TodoListApp.WebApi.Models
{
    public class TodoListTag
    {
        public int Id { get; set; }

        public int TodoListId { get; set; }

        public TodoList? TodoList { get; set; }

        public int TagId { get; set; }

        public Tag? Tag { get; set; }
    }
}
