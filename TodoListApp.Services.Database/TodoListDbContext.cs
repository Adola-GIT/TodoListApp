// <copyright file="TodoListDbContext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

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

        public DbSet<TodoList> TodoList => this.Set<TodoList>();

        public DbSet<TodoItem> TodoItem => this.Set<TodoItem>();

        public DbSet<TodoListEntity> TodoListEntity => this.Set<TodoListEntity>();
    }
}
