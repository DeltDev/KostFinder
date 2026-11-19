using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddKostIsRecommended : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRecommended",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRecommended",
                table: "KostProperties");
        }
    }
}
