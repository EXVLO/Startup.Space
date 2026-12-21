using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLandingAboutUs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "site_text",
                keyColumn: "text_key",
                keyValue: "crew.label");

            migrationBuilder.DeleteData(
                table: "site_text",
                keyColumn: "text_key",
                keyValue: "crew.link");

            migrationBuilder.DeleteData(
                table: "site_text",
                keyColumn: "text_key",
                keyValue: "crew.title");

            migrationBuilder.InsertData(
                table: "site_text",
                columns: new[] { "text_key", "date_modified", "value" },
                values: new object[,]
                {
                    { "about_us.label", null, "Who we are" },
                    { "about_us.link", null, "More about us" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "site_text",
                keyColumn: "text_key",
                keyValue: "about_us.label");

            migrationBuilder.DeleteData(
                table: "site_text",
                keyColumn: "text_key",
                keyValue: "about_us.link");

            migrationBuilder.InsertData(
                table: "site_text",
                columns: new[] { "text_key", "date_modified", "value" },
                values: new object[,]
                {
                    { "crew.label", null, "Team & Mentors" },
                    { "crew.link", null, "More about the crew" },
                    { "crew.title", null, "Meet the Crew" }
                });
        }
    }
}
