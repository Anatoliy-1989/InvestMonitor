using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invest.Repository.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class CorrectionOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Uid",
                table: "Instruments",
                newName: "TBankUid");

            migrationBuilder.RenameColumn(
                name: "InstrumentIsin",
                table: "InstrumentPrices",
                newName: "Isin");

            migrationBuilder.CreateTable(
                name: "InstrumentRanges",
                columns: table => new
                {
                    Isin = table.Column<string>(type: "text", nullable: false),
                    From = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    To = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentRanges", x => new { x.Isin, x.From });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentRanges");

            migrationBuilder.RenameColumn(
                name: "TBankUid",
                table: "Instruments",
                newName: "Uid");

            migrationBuilder.RenameColumn(
                name: "Isin",
                table: "InstrumentPrices",
                newName: "InstrumentIsin");
        }
    }
}
