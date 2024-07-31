using TodoListApp.WebApi.Models.Dtos;

namespace TodoListApp.WebApi.Models.Results
{
    public class GetTodoListResult
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? UserId { get; set; }

        public List<TagDto>? Tags { get; set; }
    }
}
