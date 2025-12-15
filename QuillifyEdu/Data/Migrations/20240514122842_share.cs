using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuillifyEdu.Data.Migrations
{
    /// <inheritdoc />
    public partial class share : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shared",
                table: "DefaultNote",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shared",
                table: "DefaultNote");
        }
    }
}
