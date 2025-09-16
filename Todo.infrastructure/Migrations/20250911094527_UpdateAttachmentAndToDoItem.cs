using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Todo.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttachmentAndToDoItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachments_ToDoItems_ToDoItemId",
                table: "Attachments");

            migrationBuilder.AlterColumn<int>(
                name: "ToDoItemId",
                table: "Attachments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_ToDoItems_ToDoItemId",
                table: "Attachments",
                column: "ToDoItemId",
                principalTable: "ToDoItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachments_ToDoItems_ToDoItemId",
                table: "Attachments");

            migrationBuilder.AlterColumn<int>(
                name: "ToDoItemId",
                table: "Attachments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_ToDoItems_ToDoItemId",
                table: "Attachments",
                column: "ToDoItemId",
                principalTable: "ToDoItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
