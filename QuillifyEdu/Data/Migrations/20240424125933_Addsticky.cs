using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuillifyEdu.Data.Migrations
{
    /// <inheritdoc />
    public partial class Addsticky : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "backgroundtype",
                table: "DefaultNote",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "stickytext",
                table: "DefaultNote",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "backgroundtype",
                table: "DefaultNote");

            migrationBuilder.DropColumn(
                name: "stickytext",
                table: "DefaultNote");
        }
    }
}
