using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAboutUsSitePage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "site_page",
                columns: new[] { "site_page_id", "content", "date_modified", "slug", "title" },
                values: new object[] { 3, "Startup.Lab is where students show the startups they are building. Founders publish their startups, learn with the Founders Toolkit, follow the news, and get advice from our mentors.", null, "about", "About Us" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "site_page",
                keyColumn: "site_page_id",
                keyValue: 3);
        }
    }
}
