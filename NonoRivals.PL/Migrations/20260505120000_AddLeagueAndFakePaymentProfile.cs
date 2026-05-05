using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NonoRivals.PL.Migrations
{
    public partial class AddLeagueAndFakePaymentProfile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "League",
                table: "tblPlayers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "League",
                table: "tblAgeZipBrackets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PendingLeague",
                table: "tblPlayers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PendingLeagueEffectiveDateUtc",
                table: "tblPlayers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tblFakePaymentProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CardholderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cvv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillingZip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFakePaymentProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFakePaymentProfiles_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId_ZipBracketId_League",
                table: "tblAgeZipBrackets",
                columns: new[] { "AgeBracketId", "ZipBracketId", "League" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblFakePaymentProfiles_PlayerId",
                table: "tblFakePaymentProfiles",
                column: "PlayerId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblFakePaymentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId_ZipBracketId_League",
                table: "tblAgeZipBrackets");

            migrationBuilder.DropColumn(
                name: "League",
                table: "tblPlayers");

            migrationBuilder.DropColumn(
                name: "League",
                table: "tblAgeZipBrackets");

            migrationBuilder.DropColumn(
                name: "PendingLeague",
                table: "tblPlayers");

            migrationBuilder.DropColumn(
                name: "PendingLeagueEffectiveDateUtc",
                table: "tblPlayers");
        }
    }
}
