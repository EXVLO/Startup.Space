using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStartupCreator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "creator_id",
                table: "startup",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_startup_creator_id",
                table: "startup",
                column: "creator_id");

            migrationBuilder.AddForeignKey(
                name: "fk_startup_asp_net_users_creator_id",
                table: "startup",
                column: "creator_id",
                principalTable: "user",
                principalColumn: "user_id",
                onDelete: ReferentialAction.SetNull);

            // Existing startups get their first founder (lowest user id) as creator. Startups without founders stay null.
            migrationBuilder.Sql(
                """
                UPDATE startup AS st
                SET creator_id = (SELECT MIN(us.user_id) FROM user_startup AS us WHERE us.startup_id = st.startup_id)
                WHERE st.creator_id IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_startup_asp_net_users_creator_id",
                table: "startup");

            migrationBuilder.DropIndex(
                name: "ix_startup_creator_id",
                table: "startup");

            migrationBuilder.DropColumn(
                name: "creator_id",
                table: "startup");
        }
    }
}
