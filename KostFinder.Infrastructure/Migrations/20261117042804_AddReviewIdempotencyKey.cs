using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewIdempotencyKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "Reviews",
                type: "TEXT",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId_IdempotencyKey",
                table: "Reviews",
                columns: new[] { "UserId", "IdempotencyKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_UserId_IdempotencyKey",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "Reviews");
        }
    }
}
