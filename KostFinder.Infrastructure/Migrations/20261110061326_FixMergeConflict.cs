using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <summary>
    ///     Merge resolution kept only for migration history. The earlier <c>AddRefreshTokenTable</c> migration
    ///     already creates the final <c>RefreshTokens</c> table (Id, UserId, Token, ExpiresAt, CreatedAt,
    ///     RevokedAt), and <c>RemoveReplacedByTokenFromRefreshTokenTable</c> already drops <c>ReplacedByToken</c>.
    ///     This migration used to rename a singular <c>RefreshToken</c> table that no migration ever creates, so
    ///     it failed on every fresh database. Both directions are intentionally empty.
    /// </summary>
    public partial class FixMergeConflict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
