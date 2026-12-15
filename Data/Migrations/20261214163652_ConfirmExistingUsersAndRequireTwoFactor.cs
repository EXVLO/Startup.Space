using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class ConfirmExistingUsersAndRequireTwoFactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Accounts made before email confirmation and 2FA count as confirmed, and like every account they now need the emailed login code.
            // Lockout is switched on so too many wrong codes pause the login.
            migrationBuilder.Sql("UPDATE \"user\" SET email_confirmed = TRUE, two_factor_enabled = TRUE, lockout_enabled = TRUE;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nothing to undo: which accounts were confirmed before is not known anymore.
        }
    }
}
