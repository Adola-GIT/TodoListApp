using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class TodoListUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder?.AddColumn<string>(
                name: "UserId",
                table: "TodoList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: " ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder?.DropColumn(
                name: "UserId",
                table: "TodoList");
        }
    }
}
