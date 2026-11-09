using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KostFinder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoreDomainModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    IconName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KostProperties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OwnerId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Latitude = table.Column<decimal>(type: "TEXT", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "TEXT", precision: 9, scale: 6, nullable: false),
                    GmapsUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DistanceToOfficeMeters = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    BasePriceMonthly = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ElectricityIncluded = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    WaterIncluded = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    TotalRooms = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    AvailableRooms = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    ContactWhatsApp = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    IsEmployeeRecommended = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Draft"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KostProperties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KostProperties_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "KostFacilities",
                columns: table => new
                {
                    KostId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FacilityId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KostFacilities", x => new { x.KostId, x.FacilityId });
                    table.ForeignKey(
                        name: "FK_KostFacilities_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KostFacilities_KostProperties_KostId",
                        column: x => x.KostId,
                        principalTable: "KostProperties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KostImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    KostId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ThumbnailPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Caption = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KostImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KostImages_KostProperties_KostId",
                        column: x => x.KostId,
                        principalTable: "KostProperties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Facilities_Name",
                table: "Facilities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KostFacilities_FacilityId",
                table: "KostFacilities",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_KostImages_KostId_DisplayOrder",
                table: "KostImages",
                columns: new[] { "KostId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_OwnerId",
                table: "KostProperties",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_Status",
                table: "KostProperties",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_KostProperties_Type",
                table: "KostProperties",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KostFacilities");

            migrationBuilder.DropTable(
                name: "KostImages");

            migrationBuilder.DropTable(
                name: "Facilities");

            migrationBuilder.DropTable(
                name: "KostProperties");
        }
    }
}
