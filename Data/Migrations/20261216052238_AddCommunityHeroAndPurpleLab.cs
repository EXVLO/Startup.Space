using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityHeroAndPurpleLab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_highlighted",
                table: "user",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_highlighted",
                table: "startup",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "site_page",
                keyColumn: "site_page_id",
                keyValue: 3,
                column: "content",
                value: "PurpleLab is where students show the startups they are building. Founders publish their startups, learn with the Founders Toolkit, follow the news, and get advice from our mentors.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_highlighted",
                table: "user");

            migrationBuilder.DropColumn(
                name: "is_highlighted",
                table: "startup");

            migrationBuilder.UpdateData(
                table: "site_page",
                keyColumn: "site_page_id",
                keyValue: 3,
                column: "content",
                value: "Startup.Lab is where students show the startups they are building. Founders publish their startups, learn with the Founders Toolkit, follow the news, and get advice from our mentors.");
        }
    }
}
