using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePublicationStatusToPrivatePublic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "KostProperties",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "Private",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 20,
                oldDefaultValue: "Draft");

            migrationBuilder.Sql("UPDATE KostProperties SET Status = 'Public' WHERE Status = 'Published';");
            migrationBuilder.Sql("UPDATE KostProperties SET Status = 'Private' WHERE Status IN ('Draft', 'Archived');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE KostProperties SET Status = 'Published' WHERE Status = 'Public';");
            migrationBuilder.Sql("UPDATE KostProperties SET Status = 'Draft' WHERE Status = 'Private';");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "KostProperties",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "Draft",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 20,
                oldDefaultValue: "Private");
        }
    }
}
