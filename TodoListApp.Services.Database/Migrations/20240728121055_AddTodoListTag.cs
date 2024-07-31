using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class AddTodoListTag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoItem_TodoList_TodoListId",
                table: "TodoItem");
#pragma warning restore CA1062 // Validate arguments of public methods

            _ = migrationBuilder.DropTable(
                name: "TodoListEntity");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoList",
                table: "TodoList");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoItem",
                table: "TodoItem");

            _ = migrationBuilder.RenameTable(
                name: "TodoList",
                newName: "TodoLists");

            _ = migrationBuilder.RenameTable(
                name: "TodoItem",
                newName: "TodoItems");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoItem_TodoListId",
                table: "TodoItems",
                newName: "IX_TodoItems_TodoListId");

            _ = migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TodoLists",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoLists",
                table: "TodoLists",
                column: "Id");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoItems",
                table: "TodoItems",
                column: "Id");

            _ = migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_Tags", x => x.Id);
                });

            _ = migrationBuilder.CreateTable(
                name: "TodoListTags",
                columns: table => new
                {
                    TodoListId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_TodoListTags", x => new { x.TodoListId, x.TagId });
                    _ = table.ForeignKey(
                        name: "FK_TodoListTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    _ = table.ForeignKey(
                        name: "FK_TodoListTags_TodoLists_TodoListId",
                        column: x => x.TodoListId,
                        principalTable: "TodoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            _ = migrationBuilder.CreateIndex(
                name: "IX_TodoListTags_TagId",
                table: "TodoListTags",
                column: "TagId");

            _ = migrationBuilder.AddForeignKey(
                name: "FK_TodoItems_TodoLists_TodoListId",
                table: "TodoItems",
                column: "TodoListId",
                principalTable: "TodoLists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoItems_TodoLists_TodoListId",
                table: "TodoItems");
#pragma warning restore CA1062 // Validate arguments of public methods

            _ = migrationBuilder.DropTable(
                name: "TodoListTags");

            _ = migrationBuilder.DropTable(
                name: "Tags");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoLists",
                table: "TodoLists");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoItems",
                table: "TodoItems");

            _ = migrationBuilder.RenameTable(
                name: "TodoLists",
                newName: "TodoList");

            _ = migrationBuilder.RenameTable(
                name: "TodoItems",
                newName: "TodoItem");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoItems_TodoListId",
                table: "TodoItem",
                newName: "IX_TodoItem_TodoListId");

            _ = migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TodoList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: " ",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoList",
                table: "TodoList",
                column: "Id");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoItem",
                table: "TodoItem",
                column: "Id");

            _ = migrationBuilder.CreateTable(
                name: "TodoListEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_TodoListEntity", x => x.Id);
                });

            _ = migrationBuilder.AddForeignKey(
                name: "FK_TodoItem_TodoList_TodoListId",
                table: "TodoItem",
                column: "TodoListId",
                principalTable: "TodoList",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
