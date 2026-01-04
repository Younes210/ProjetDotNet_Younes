using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjetDotNet.Server.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VenueName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    Row = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Seats_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservationSeats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    SeatId = table.Column<int>(type: "int", nullable: false),
                    SeatId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationSeats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservationSeats_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservationSeats_Seats_SeatId",
                        column: x => x.SeatId,
                        principalTable: "Seats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservationSeats_Seats_SeatId1",
                        column: x => x.SeatId1,
                        principalTable: "Seats",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "Name", "VenueName" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 13, 15, 17, 31, 31, DateTimeKind.Utc).AddTicks(5122), "Gala de boxe professionnelle", "Nuit des Champions", "Brussels Fight Arena" },
                    { 2, new DateTime(2025, 12, 23, 15, 17, 31, 31, DateTimeKind.Utc).AddTicks(5129), "Gala universitaire", "Helb Boxing Night", "HELB Sports Hall" }
                });

            migrationBuilder.InsertData(
                table: "Seats",
                columns: new[] { "Id", "EventId", "IsReserved", "Number", "Price", "Row", "Zone" },
                values: new object[,]
                {
                    { 1, 1, false, 1, 50m, 1, "N" },
                    { 2, 1, false, 2, 50m, 1, "N" },
                    { 3, 1, false, 3, 50m, 1, "N" },
                    { 4, 1, false, 4, 50m, 1, "N" },
                    { 5, 1, false, 5, 50m, 1, "N" },
                    { 6, 1, false, 6, 50m, 1, "N" },
                    { 7, 1, false, 7, 50m, 1, "N" },
                    { 8, 1, false, 8, 50m, 1, "N" },
                    { 9, 1, false, 9, 50m, 1, "N" },
                    { 10, 1, false, 10, 50m, 1, "N" },
                    { 11, 1, false, 1, 50m, 2, "N" },
                    { 12, 1, false, 2, 50m, 2, "N" },
                    { 13, 1, false, 3, 50m, 2, "N" },
                    { 14, 1, false, 4, 50m, 2, "N" },
                    { 15, 1, false, 5, 50m, 2, "N" },
                    { 16, 1, false, 6, 50m, 2, "N" },
                    { 17, 1, false, 7, 50m, 2, "N" },
                    { 18, 1, false, 8, 50m, 2, "N" },
                    { 19, 1, false, 9, 50m, 2, "N" },
                    { 20, 1, false, 10, 50m, 2, "N" },
                    { 21, 1, false, 1, 50m, 3, "N" },
                    { 22, 1, false, 2, 50m, 3, "N" },
                    { 23, 1, false, 3, 50m, 3, "N" },
                    { 24, 1, false, 4, 50m, 3, "N" },
                    { 25, 1, false, 5, 50m, 3, "N" },
                    { 26, 1, false, 6, 50m, 3, "N" },
                    { 27, 1, false, 7, 50m, 3, "N" },
                    { 28, 1, false, 8, 50m, 3, "N" },
                    { 29, 1, false, 9, 50m, 3, "N" },
                    { 30, 1, false, 10, 50m, 3, "N" },
                    { 31, 1, false, 1, 50m, 4, "N" },
                    { 32, 1, false, 2, 50m, 4, "N" },
                    { 33, 1, false, 3, 50m, 4, "N" },
                    { 34, 1, false, 4, 50m, 4, "N" },
                    { 35, 1, false, 5, 50m, 4, "N" },
                    { 36, 1, false, 6, 50m, 4, "N" },
                    { 37, 1, false, 7, 50m, 4, "N" },
                    { 38, 1, false, 8, 50m, 4, "N" },
                    { 39, 1, false, 9, 50m, 4, "N" },
                    { 40, 1, false, 10, 50m, 4, "N" },
                    { 41, 1, false, 1, 50m, 5, "N" },
                    { 42, 1, false, 2, 50m, 5, "N" },
                    { 43, 1, false, 3, 50m, 5, "N" },
                    { 44, 1, false, 4, 50m, 5, "N" },
                    { 45, 1, false, 5, 50m, 5, "N" },
                    { 46, 1, false, 6, 50m, 5, "N" },
                    { 47, 1, false, 7, 50m, 5, "N" },
                    { 48, 1, false, 8, 50m, 5, "N" },
                    { 49, 1, false, 9, 50m, 5, "N" },
                    { 50, 1, false, 10, 50m, 5, "N" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationSeats_ReservationId",
                table: "ReservationSeats",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationSeats_SeatId",
                table: "ReservationSeats",
                column: "SeatId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationSeats_SeatId1",
                table: "ReservationSeats",
                column: "SeatId1");

            migrationBuilder.CreateIndex(
                name: "IX_Seats_EventId",
                table: "Seats",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReservationSeats");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Seats");

            migrationBuilder.DropTable(
                name: "Events");
        }
    }
}
