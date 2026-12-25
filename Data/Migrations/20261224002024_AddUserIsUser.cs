using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIsUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_user",
                table: "user",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            // Existing accounts that are only an admin (no mentor or investor role, no startup) stop being shown as founders.
            migrationBuilder.Sql("""
                UPDATE "user" u
                SET is_user = false
                WHERE u.is_admin
                  AND NOT u.is_mentor
                  AND NOT u.is_investor
                  AND NOT EXISTS (SELECT 1 FROM user_startup us WHERE us.user_id = u.user_id);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_user",
                table: "user");
        }
    }
}
