// <copyright file="TodoListDbContext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// This class is an integral part of our data access layer and is used for interacting with the database."

using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;

namespace TodoListApp.Services.Database
{
    public class TodoListDbContext : DbContext
    {
        public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
            : base(options)
        {
        }

        public DbSet<TodoList> TodoLists => this.Set<TodoList>();

        public DbSet<TodoItem> TodoItems => this.Set<TodoItem>();

        public DbSet<Tag> Tags => this.Set<Tag>();

        public DbSet<TodoListTag> TodoListTags => this.Set<TodoListTag>();

        public DbSet<Comment> Comments => this.Set<Comment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

#pragma warning disable CA1062 // Validate arguments of public methods
            _ = modelBuilder.Entity<TodoItem>()
                    .HasMany(tl => tl.Comments)
                    .WithOne(ti => ti.TodoItem)
                    .HasForeignKey(ti => ti.TodoItemId);
#pragma warning restore CA1062 // Validate arguments of public methods

            _ = modelBuilder.Entity<TodoList>()
                    .HasMany(tl => tl.Items)
                    .WithOne(ti => ti.TodoList)
                    .HasForeignKey(ti => ti.TodoListId);

            _ = modelBuilder.Entity<TodoListTag>()
                    .HasKey(tlt => tlt.Id); // composite key

            _ = modelBuilder.Entity<TodoListTag>()
                    .HasOne(tlt => tlt.TodoList)
                    .WithMany(tl => tl.TodoListTags)
                    .HasForeignKey(tlt => tlt.TodoListId);

            _ = modelBuilder.Entity<TodoListTag>()
                    .HasOne(tlt => tlt.Tag)
                    .WithMany(t => t.TodoListTags)
                    .HasForeignKey(tlt => tlt.TagId);
        }
    }
}
