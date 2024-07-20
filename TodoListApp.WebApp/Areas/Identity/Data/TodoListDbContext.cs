using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApp.Areas.Identity.Data;

public class TodoListDbContext : IdentityDbContext<TodoListUser>
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

#pragma warning disable S1185 // Overriding members should do more than simply call the same member in the base class
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
#pragma warning restore S1185 // Overriding members should do more than simply call the same member in the base class
}
