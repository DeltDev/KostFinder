using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomsOfficesAndRefactorDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableRooms",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "DistanceToOfficeMeters",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "ElectricityIncluded",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "TotalRooms",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "WaterIncluded",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "KostImages");

            migrationBuilder.RenameColumn(
                name: "ContactWhatsApp",
                table: "KostProperties",
                newName: "ContactNumber");

            migrationBuilder.AlterColumn<string>(
                name: "GmapsUrl",
                table: "KostProperties",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "KostProperties",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "KostProperties",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "KostProperties",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Caption",
                table: "KostImages",
                type: "TEXT",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Offices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Latitude = table.Column<decimal>(type: "TEXT", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "TEXT", precision: 9, scale: 6, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    KostId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AvailableRooms = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    PriceMonthly = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Length = table.Column<decimal>(type: "TEXT", precision: 4, scale: 2, nullable: true),
                    Width = table.Column<decimal>(type: "TEXT", precision: 4, scale: 2, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_KostProperties_KostId",
                        column: x => x.KostId,
                        principalTable: "KostProperties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KostOfficeDistances",
                columns: table => new
                {
                    KostId = table.Column<Guid>(type: "TEXT", nullable: false),
                    OfficeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DistanceMeters = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KostOfficeDistances", x => new { x.KostId, x.OfficeId });
                    table.ForeignKey(
                        name: "FK_KostOfficeDistances_KostProperties_KostId",
                        column: x => x.KostId,
                        principalTable: "KostProperties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KostOfficeDistances_Offices_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "Offices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomFacilities",
                columns: table => new
                {
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FacilityId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomFacilities", x => new { x.RoomId, x.FacilityId });
                    table.ForeignKey(
                        name: "FK_RoomFacilities_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomFacilities_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ThumbnailPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Caption = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomImages_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_CreatedByUserId",
                table: "KostProperties",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_UpdatedByUserId",
                table: "KostProperties",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_KostOfficeDistances_OfficeId",
                table: "KostOfficeDistances",
                column: "OfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomFacilities_FacilityId",
                table: "RoomFacilities",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomImages_RoomId_DisplayOrder",
                table: "RoomImages",
                columns: new[] { "RoomId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_KostId",
                table: "Rooms",
                column: "KostId");

            migrationBuilder.AddForeignKey(
                name: "FK_KostProperties_AspNetUsers_CreatedByUserId",
                table: "KostProperties",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_KostProperties_AspNetUsers_UpdatedByUserId",
                table: "KostProperties",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KostProperties_AspNetUsers_CreatedByUserId",
                table: "KostProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_KostProperties_AspNetUsers_UpdatedByUserId",
                table: "KostProperties");

            migrationBuilder.DropTable(
                name: "KostOfficeDistances");

            migrationBuilder.DropTable(
                name: "RoomFacilities");

            migrationBuilder.DropTable(
                name: "RoomImages");

            migrationBuilder.DropTable(
                name: "Offices");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_KostProperties_CreatedByUserId",
                table: "KostProperties");

            migrationBuilder.DropIndex(
                name: "IX_KostProperties_UpdatedByUserId",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "KostProperties");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "KostProperties");

            migrationBuilder.RenameColumn(
                name: "ContactNumber",
                table: "KostProperties",
                newName: "ContactWhatsApp");

            migrationBuilder.AlterColumn<string>(
                name: "GmapsUrl",
                table: "KostProperties",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<int>(
                name: "AvailableRooms",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DistanceToOfficeMeters",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "ElectricityIncluded",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TotalRooms",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "WaterIncluded",
                table: "KostProperties",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Caption",
                table: "KostImages",
                type: "TEXT",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "KostImages",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
