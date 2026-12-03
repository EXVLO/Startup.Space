using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStartupRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "user_startup",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "role",
                table: "user_startup");
        }
    }
}
