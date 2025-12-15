using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuillifyEdu.Data.Migrations
{
    /// <inheritdoc />
    public partial class texboxes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Titlebox3",
                table: "Notes",
                newName: "textbox3");

            migrationBuilder.RenameColumn(
                name: "Titlebox2",
                table: "Notes",
                newName: "textbox2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "textbox3",
                table: "Notes",
                newName: "Titlebox3");

            migrationBuilder.RenameColumn(
                name: "textbox2",
                table: "Notes",
                newName: "Titlebox2");
        }
    }
}
