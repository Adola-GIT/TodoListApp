using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class UpdateTodoItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder?.DropColumn(
                name: "ListId",
                table: "TodoItem");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder?.AddColumn<int>(
                name: "ListId",
                table: "TodoItem",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
