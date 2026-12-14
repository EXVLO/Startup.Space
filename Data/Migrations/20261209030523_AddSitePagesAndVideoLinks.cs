using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSitePagesAndVideoLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // These columns used to store a file key. They now store a link, so the existing value is kept.
            migrationBuilder.RenameColumn(
                name: "address_key",
                table: "toolkit_video",
                newName: "url");

            migrationBuilder.RenameColumn(
                name: "address_key",
                table: "news_video",
                newName: "url");

            migrationBuilder.AlterColumn<string>(
                name: "url",
                table: "toolkit_video",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "url",
                table: "news_video",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "site_page",
                columns: table => new
                {
                    site_page_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    slug = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    date_modified = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_site_page", x => x.site_page_id);
                });

            migrationBuilder.InsertData(
                table: "site_page",
                columns: new[] { "site_page_id", "content", "date_modified", "slug", "title" },
                values: new object[,]
                {
                    { 1, "", null, "privacy", "Privacy Policy" },
                    { 2, "", null, "faq", "FAQ" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_site_page_slug",
                table: "site_page",
                column: "slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "site_page");

            migrationBuilder.AlterColumn<string>(
                name: "url",
                table: "toolkit_video",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "url",
                table: "news_video",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.RenameColumn(
                name: "url",
                table: "toolkit_video",
                newName: "address_key");

            migrationBuilder.RenameColumn(
                name: "url",
                table: "news_video",
                newName: "address_key");
        }
    }
}
