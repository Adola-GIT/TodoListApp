using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class AddTodoListTagId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoListTags",
                table: "TodoListTags");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "TodoListTags",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoListTags",
                table: "TodoListTags",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TodoListTags_TodoListId",
                table: "TodoListTags",
                column: "TodoListId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoListTags",
                table: "TodoListTags");

            migrationBuilder.DropIndex(
                name: "IX_TodoListTags_TodoListId",
                table: "TodoListTags");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "TodoListTags");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoListTags",
                table: "TodoListTags",
                columns: new[] { "TodoListId", "TagId" });
        }
    }
}
