using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixTaskTagsRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TagsId",
                table: "TaskTags",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskTags_TagsId",
                table: "TaskTags",
                column: "TagsId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskTags_Tags_TagsId",
                table: "TaskTags",
                column: "TagsId",
                principalTable: "Tags",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskTags_Tags_TagsId",
                table: "TaskTags");

            migrationBuilder.DropIndex(
                name: "IX_TaskTags_TagsId",
                table: "TaskTags");

            migrationBuilder.DropColumn(
                name: "TagsId",
                table: "TaskTags");
        }
    }
}
