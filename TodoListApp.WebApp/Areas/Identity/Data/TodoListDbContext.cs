using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Areas.Identity.Data;

public class TodoListDbContext : IdentityDbContext<TodoListUser>
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

    public DbSet<TodoItem>? TodoItem { get; set; }

    public DbSet<TodoList>? TodoList { get; set; }

    public DbSet<Tag>? Tag { get; set; }

    public DbSet<TodoListViewModel>? TodoListViewModel { get; set; }
}
