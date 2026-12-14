using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations;

/// <inheritdoc />
public partial class _20261214062739_UpdatedVersionOfModels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Tours_TourId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Users_UserId",
            table: "Bookings");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "Tours",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "Capacity",
            table: "Tours",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddColumn<int>(
            name: "CreatedByUserId",
            table: "Tours",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<decimal>(
            name: "TotalPrice",
            table: "Bookings",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.CreateIndex(
            name: "IX_Tours_CreatedByUserId",
            table: "Tours",
            column: "CreatedByUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Tours_TourId",
            table: "Bookings",
            column: "TourId",
            principalTable: "Tours",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Users_UserId",
            table: "Bookings",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Tours_Users_CreatedByUserId",
            table: "Tours",
            column: "CreatedByUserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Tours_TourId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Users_UserId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Tours_Users_CreatedByUserId",
            table: "Tours");

        migrationBuilder.DropIndex(
            name: "IX_Tours_CreatedByUserId",
            table: "Tours");

        migrationBuilder.DropColumn(
            name: "CreatedByUserId",
            table: "Tours");

        migrationBuilder.DropColumn(
            name: "TotalPrice",
            table: "Bookings");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "Tours",
            type: "decimal(18,2)",
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)");

        migrationBuilder.AlterColumn<int>(
            name: "Capacity",
            table: "Tours",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Tours_TourId",
            table: "Bookings",
            column: "TourId",
            principalTable: "Tours",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Users_UserId",
            table: "Bookings",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
