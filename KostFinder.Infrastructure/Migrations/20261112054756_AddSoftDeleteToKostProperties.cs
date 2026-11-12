using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteToKostProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "KostProperties",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_DeletedAt",
                table: "KostProperties",
                column: "DeletedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_KostProperties_DeletedAt",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "KostProperties");
        }
    }
}
