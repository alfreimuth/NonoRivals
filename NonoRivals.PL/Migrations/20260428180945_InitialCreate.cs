using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblAgeBrackets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinAge = table.Column<int>(type: "int", nullable: false),
                    MaxAge = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAgeBrackets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblDifficulties",
                columns: table => new
                {
                    Ids = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDifficulties", x => x.Ids);
                });

            migrationBuilder.CreateTable(
                name: "tblSubscriptionStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubscriptionStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTournamentStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTournamentStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblZipBrackets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinZip = table.Column<int>(type: "int", nullable: false),
                    MaxZip = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblZipBrackets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblGrids",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DifficultyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGrids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblGrids_tblDifficulties_DifficultyId",
                        column: x => x.DifficultyId,
                        principalTable: "tblDifficulties",
                        principalColumn: "Ids",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblAgeZipBrackets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgeBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAgeZipBrackets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblAgeZipBrackets_tblAgeBrackets_AgeBracketId",
                        column: x => x.AgeBracketId,
                        principalTable: "tblAgeBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblAgeZipBrackets_tblZipBrackets_ZipBracketId",
                        column: x => x.ZipBracketId,
                        principalTable: "tblZipBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCell",
                columns: table => new
                {
                    Row = table.Column<int>(type: "int", nullable: false),
                    Column = table.Column<int>(type: "int", nullable: false),
                    GridId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCell", x => new { x.GridId, x.Row, x.Column });
                    table.ForeignKey(
                        name: "FK_tblCell_tblGrids_GridId",
                        column: x => x.GridId,
                        principalTable: "tblGrids",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblClues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GridId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Index = table.Column<int>(type: "int", nullable: false),
                    ClueType = table.Column<int>(type: "int", nullable: false),
                    Values = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblClues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblClues_tblGrids_GridId",
                        column: x => x.GridId,
                        principalTable: "tblGrids",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblPuzzles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsChecked = table.Column<bool>(type: "bit", nullable: false),
                    DifficultyId = table.Column<int>(type: "int", nullable: false),
                    PuzzleErrors = table.Column<int>(type: "int", nullable: false),
                    PuzzleScore = table.Column<int>(type: "int", nullable: false),
                    PuzzleStorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GridId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPuzzles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPuzzles_tblDifficulties_DifficultyId",
                        column: x => x.DifficultyId,
                        principalTable: "tblDifficulties",
                        principalColumn: "Ids",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblPuzzles_tblGrids_GridId",
                        column: x => x.GridId,
                        principalTable: "tblGrids",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTournaments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TAZBNumber = table.Column<int>(type: "int", nullable: false),
                    AgeZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxPlayers = table.Column<int>(type: "int", nullable: false),
                    PoolValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TournamentStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTournaments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTournaments_tblAgeZipBrackets_AgeZipBracketId",
                        column: x => x.AgeZipBracketId,
                        principalTable: "tblAgeZipBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTournaments_tblTournamentStatuses_TournamentStatusId",
                        column: x => x.TournamentStatusId,
                        principalTable: "tblTournamentStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblLeaderboards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblLeaderboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblLeaderboards_tblTournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "tblTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblPrizeSplits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Place = table.Column<int>(type: "int", nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPrizeSplits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPrizeSplits_tblTournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "tblTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblPlayers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zip = table.Column<int>(type: "int", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    CurrentTournamentScore = table.Column<int>(type: "int", nullable: false),
                    ThemeId = table.Column<int>(type: "int", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LeaderboardId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AgeBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AgeZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPlayers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPlayers_tblAgeBrackets_AgeBracketId",
                        column: x => x.AgeBracketId,
                        principalTable: "tblAgeBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblPlayers_tblAgeZipBrackets_AgeZipBracketId",
                        column: x => x.AgeZipBracketId,
                        principalTable: "tblAgeZipBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tblPlayers_tblLeaderboards_LeaderboardId",
                        column: x => x.LeaderboardId,
                        principalTable: "tblLeaderboards",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblPlayers_tblTournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "tblTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblPlayers_tblZipBrackets_ZipBracketId",
                        column: x => x.ZipBracketId,
                        principalTable: "tblZipBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblPuzzleStorages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PuzzleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DifficultyId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPuzzleStorages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPuzzleStorages_tblDifficulties_DifficultyId",
                        column: x => x.DifficultyId,
                        principalTable: "tblDifficulties",
                        principalColumn: "Ids",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblPuzzleStorages_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblPuzzleStorages_tblPuzzles_PuzzleId",
                        column: x => x.PuzzleId,
                        principalTable: "tblPuzzles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblSubscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false),
                    HoldUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblSubscriptions_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblSubscriptions_tblSubscriptionStatuses_SubscriptionStatusId",
                        column: x => x.SubscriptionStatusId,
                        principalTable: "tblSubscriptionStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTelemeteryEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PuzzleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DidCheat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTelemeteryEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTelemeteryEvents_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTelemeteryEvents_tblPuzzles_PuzzleId",
                        column: x => x.PuzzleId,
                        principalTable: "tblPuzzles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblWallets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Balance = table.Column<double>(type: "float", nullable: false),
                    PendingEarnings = table.Column<double>(type: "float", nullable: false),
                    LifetimeEarnings = table.Column<double>(type: "float", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblWallets_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("11b6d01a-a37b-44b0-907f-f8cc561e1c45"), 72, 69, "69-72" },
                    { new Guid("24f988a3-4b28-45a0-a8ac-c500360f736c"), 32, 29, "29-32" },
                    { new Guid("3630d27b-e0ef-40a7-92f8-429707f0d18a"), 100, 97, "97-100" },
                    { new Guid("42006b7b-a0ad-46b8-9344-8978c6eca63b"), 24, 21, "21-24" },
                    { new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), 16, 13, "13-16" },
                    { new Guid("4e277d22-082c-489f-9221-fdccee4c8274"), 76, 73, "73-76" },
                    { new Guid("505899d0-a8b9-40a0-ae2a-f6038a43d1f8"), 12, 9, "9-12" },
                    { new Guid("56e01c76-3a3c-4db4-b655-eee142ee999d"), 8, 5, "5-8" },
                    { new Guid("58323a1b-5571-422b-9e59-65e3a77c17f8"), 56, 53, "53-56" },
                    { new Guid("5d65bb87-5f06-4747-802d-4b6d23658bd4"), 20, 17, "17-20" },
                    { new Guid("686d2e07-079f-429f-bd53-a793894a116a"), 4, 0, "0-4" },
                    { new Guid("6b67d0cd-b0e3-41d0-a889-5f6db1c61b50"), 64, 61, "61-64" },
                    { new Guid("6f677c45-d63c-4e57-89e7-22291d65686c"), 28, 25, "25-28" },
                    { new Guid("7373d446-cf1e-43f1-bc33-ccd173bf6dd4"), 60, 57, "57-60" },
                    { new Guid("75be1b53-dce7-41a8-88aa-5fd2ded7d931"), 40, 37, "37-40" },
                    { new Guid("7a137e80-8516-40e1-b833-9371e2424001"), 52, 49, "49-52" },
                    { new Guid("8506e703-f719-4de7-9e44-da9e64ab81be"), 44, 41, "41-44" },
                    { new Guid("9f3e2c8d-0ac0-44b9-9424-76ab94da3a01"), 84, 81, "81-84" },
                    { new Guid("aba8ad5d-5868-42d7-923d-0aa902d7b25b"), 96, 93, "93-96" },
                    { new Guid("b3c58de3-68e2-406b-98c5-8d479debfe00"), 88, 85, "85-88" },
                    { new Guid("cb85d3b7-0323-4dd8-ad6c-d5ecc9b97f2d"), 36, 33, "33-36" },
                    { new Guid("d4581a42-8369-4d88-8af0-010c53fd9c3b"), 80, 77, "77-80" },
                    { new Guid("e6aa1fa6-5fb5-4f5f-87b1-09160834f41f"), 92, 89, "89-92" },
                    { new Guid("eb236947-a17f-43c6-9348-5767cb8c89a1"), 48, 45, "45-48" },
                    { new Guid("f9d80a3d-6f9e-4462-9426-a1bc41c29599"), 68, 65, "65-68" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Ids", "Id", "Name" },
                values: new object[,]
                {
                    { 1, new Guid("972056a9-d131-4281-b69b-16438e11f9d5"), "Practice" },
                    { 2, new Guid("73a88252-68cc-4282-891f-67b59fe7bb0c"), "Easy" },
                    { 3, new Guid("1155559c-f609-4174-ad72-b1c749776456"), "Medium" },
                    { 4, new Guid("474504c5-94cf-4089-8fde-2abd9bd9e0d5"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("4013e762-a7b0-444e-a878-cd6d78f8ed1d"), "HoldingForTournament" },
                    { new Guid("7c7024de-316b-4558-8abf-092899a427db"), "Active" },
                    { new Guid("c93f4698-d0b6-4b3b-9142-cd1d6b8b343c"), "Inactive" },
                    { new Guid("cd6492e9-5187-4f35-a306-d94a7d5eab6b"), "Cancelled" },
                    { new Guid("d5b1333b-83cd-4f24-9a8e-bf76c82219cd"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0624692f-4ec0-4b73-b1a7-58aad2d5048a"), "Completed" },
                    { new Guid("61a473cf-4f2d-4036-8c20-238d4435e502"), "Cancelled" },
                    { new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c"), "Active" },
                    { new Guid("fd40ff30-4e50-4c62-a3db-afd59394b75f"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("000673c0-8304-482c-a359-d41ec0b9ab37"), "10000-10099", 10099, 10000 },
                    { new Guid("00cf8ecd-ede9-4cbe-a72b-008b5ed53f1e"), "10400-10499", 10499, 10400 },
                    { new Guid("0541c00b-acab-445e-9912-53d045b3b1f6"), "10500-10599", 10599, 10500 },
                    { new Guid("1d89da19-8bba-47e6-b04a-531ea77d4507"), "11000-11099", 11099, 11000 },
                    { new Guid("1ea4a086-5237-4dbc-b1d8-8e28ec6c1c03"), "10800-10899", 10899, 10800 },
                    { new Guid("4fc5b764-8ba3-4a56-bf67-aa22faeebc91"), "10600-10699", 10699, 10600 },
                    { new Guid("76322627-7d38-40fa-b3b7-3a0ce8ee17bb"), "10300-10399", 10399, 10300 },
                    { new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1"), "10100-10199", 10199, 10100 },
                    { new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f"), "10200-10299", 10299, 10200 },
                    { new Guid("90b26b2b-2fbf-4058-bd6f-167cdbd14cb5"), "10700-10799", 10799, 10700 },
                    { new Guid("b1023184-b005-4231-9853-62352d0ba073"), "10900-10999", 10999, 10900 },
                    { new Guid("c83f933d-4d8a-494b-a162-3c1ad2c15708"), "11100-11199", 11199, 11100 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new Guid("56e01c76-3a3c-4db4-b655-eee142ee999d"), new Guid("000673c0-8304-482c-a359-d41ec0b9ab37") },
                    { new Guid("345b976d-1b9f-4431-bb8a-3fb6c95f506b"), new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1") },
                    { new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new Guid("505899d0-a8b9-40a0-ae2a-f6038a43d1f8"), new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("28e0b9d0-65ea-4884-8034-3edd5b3dd649"), 2 },
                    { new Guid("8276aad8-e9f0-4d09-b441-43c5382df020"), 3 },
                    { new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 1 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 1 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 1 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 1 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 1 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 1 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 1 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 1 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 1 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("1c8347da-748f-4451-b309-aeca0c53a6b1"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, "1" },
                    { new Guid("34a04705-66a6-486a-8f29-a9a0aff81f65"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, "1" },
                    { new Guid("3c048ad4-f2c5-4093-891b-409cfd0cac12"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, "1" },
                    { new Guid("3e334500-531c-4b75-b311-b805c5378996"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, "1" },
                    { new Guid("5e53f826-c188-47cc-8533-1775161faab0"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, "1" },
                    { new Guid("625e647c-e8ec-4819-9085-fc8d288ed900"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, "1" },
                    { new Guid("7a8ff1bd-b5fa-4a65-a198-3e45b5619815"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, "1" },
                    { new Guid("8063e715-7dea-468b-8e7b-287ca79be4ee"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, "1" },
                    { new Guid("899c4c11-1507-447b-b6f1-a839073318d0"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, "1" },
                    { new Guid("8b62160c-559a-4e56-890e-10b140a703d6"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, "1" },
                    { new Guid("8e23f0a5-a947-4aeb-88c7-3e427f16902a"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, "1" },
                    { new Guid("bddebfd8-7964-4350-bed4-5cd6541853e4"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, "1" },
                    { new Guid("be92db69-e502-40f0-ab4e-7038ce4ad4bf"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, "1" },
                    { new Guid("c5d0ac08-80f3-4e12-9699-e30bc29dd377"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, "1" },
                    { new Guid("d0ddd290-7014-479b-9339-2989f922a5eb"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, "1" },
                    { new Guid("d88feffd-73a3-45cd-b9b4-0019459908f8"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, "1" },
                    { new Guid("ddd6ef85-d889-4347-937c-ffd784d45ce3"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, "1" },
                    { new Guid("ded7e84f-9428-4913-b262-ff99aa94c6a3"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, "1" },
                    { new Guid("e62f8461-06ce-4b47-93c3-84916f11d1d7"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, "1" },
                    { new Guid("fc529303-8cc8-43cd-8434-767b7c73e0a0"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("23468745-7a92-40da-a909-ac1a5deff029"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateTime(2026, 4, 28, 13, 9, 43, 303, DateTimeKind.Local).AddTicks(8876), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(5196), 10, 0m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(4518), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") },
                    { new Guid("c2229a46-efe5-4d7c-b714-bdb4adae49f2"), new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6637), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6651), 10, 70m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6648), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") },
                    { new Guid("cd2834c5-9495-4e4e-b22e-1adc8117cf74"), new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6656), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6659), 10, 70m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6658), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), 26, new Guid("6f677c45-d63c-4e57-89e7-22291d65686c"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Alpha", 90210, new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("778c0523-5e06-4076-a5b2-6c4079d167c8"), 40, new Guid("42006b7b-a0ad-46b8-9344-8978c6eca63b"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Charlie", 10001, new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1"), "hashed" },
                    { new Guid("fe281d94-1da4-4ef4-9d71-ff1c4e1c56ae"), 15, new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Bravo", 15000, new Guid("000673c0-8304-482c-a359-d41ec0b9ab37"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("2b0a4e4b-8ab3-4997-b276-1331b40375c0"), 45m, 1, new Guid("23468745-7a92-40da-a909-ac1a5deff029") },
                    { new Guid("670ee1af-bb10-4fe7-bb97-0b54254b9a79"), 10m, 2, new Guid("23468745-7a92-40da-a909-ac1a5deff029") },
                    { new Guid("e6bf882e-2a89-49b9-b23b-36dcaead0657"), 5m, 3, new Guid("23468745-7a92-40da-a909-ac1a5deff029") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "DifficultyId", "IsActive", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("600e53fe-eccf-4ea1-ab72-4b11b2eeec77"), 1, true, new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("92bb40fa-8416-43d9-baef-9f83dd8f2990"), true, new DateTime(2026, 4, 28, 18, 9, 43, 382, DateTimeKind.Utc).AddTicks(4880), null, null, new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new DateTime(2026, 3, 28, 13, 9, 43, 382, DateTimeKind.Local).AddTicks(6135), new Guid("7c7024de-316b-4558-8abf-092899a427db") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("108c5772-45f2-440b-87f3-123b0f0a3908"), false, new DateTime(2026, 4, 28, 13, 9, 43, 395, DateTimeKind.Local).AddTicks(2151), new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e"), new DateTime(2026, 4, 28, 13, 4, 43, 395, DateTimeKind.Local).AddTicks(1186) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("4b6228be-4394-48d9-b8d8-0a1fe555d414"), 50.0, new DateTime(2026, 4, 28, 13, 9, 43, 379, DateTimeKind.Local).AddTicks(9668), 200.0, 10.0, new Guid("fe281d94-1da4-4ef4-9d71-ff1c4e1c56ae") },
                    { new Guid("533dcb23-c288-4804-ac40-4b28b94a16b6"), 100.0, new DateTime(2026, 4, 28, 13, 9, 43, 379, DateTimeKind.Local).AddTicks(9021), 500.0, 20.0, new Guid("45f31085-0767-40c4-a02e-58e8818059a4") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId",
                table: "tblAgeZipBrackets",
                column: "AgeBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_ZipBracketId",
                table: "tblAgeZipBrackets",
                column: "ZipBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCell_GridId_Row_Column",
                table: "tblCell",
                columns: new[] { "GridId", "Row", "Column" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblClues_GridId_ClueType_Index",
                table: "tblClues",
                columns: new[] { "GridId", "ClueType", "Index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblGrids_DifficultyId",
                table: "tblGrids",
                column: "DifficultyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblLeaderboards_TournamentId",
                table: "tblLeaderboards",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlayers_AgeBracketId",
                table: "tblPlayers",
                column: "AgeBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlayers_AgeZipBracketId",
                table: "tblPlayers",
                column: "AgeZipBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlayers_LeaderboardId",
                table: "tblPlayers",
                column: "LeaderboardId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlayers_TournamentId",
                table: "tblPlayers",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlayers_ZipBracketId",
                table: "tblPlayers",
                column: "ZipBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPrizeSplits_TournamentId",
                table: "tblPrizeSplits",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_DifficultyId",
                table: "tblPuzzles",
                column: "DifficultyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_GridId",
                table: "tblPuzzles",
                column: "GridId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_DifficultyId",
                table: "tblPuzzleStorages",
                column: "DifficultyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PlayerId_DifficultyId",
                table: "tblPuzzleStorages",
                columns: new[] { "PlayerId", "DifficultyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PuzzleId",
                table: "tblPuzzleStorages",
                column: "PuzzleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblSubscriptions_PlayerId",
                table: "tblSubscriptions",
                column: "PlayerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblSubscriptions_SubscriptionStatusId",
                table: "tblSubscriptions",
                column: "SubscriptionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTelemeteryEvents_PlayerId",
                table: "tblTelemeteryEvents",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTelemeteryEvents_PuzzleId",
                table: "tblTelemeteryEvents",
                column: "PuzzleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTournaments_AgeZipBracketId",
                table: "tblTournaments",
                column: "AgeZipBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTournaments_TournamentStatusId",
                table: "tblTournaments",
                column: "TournamentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_tblWallets_PlayerId",
                table: "tblWallets",
                column: "PlayerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCell");

            migrationBuilder.DropTable(
                name: "tblClues");

            migrationBuilder.DropTable(
                name: "tblPrizeSplits");

            migrationBuilder.DropTable(
                name: "tblPuzzleStorages");

            migrationBuilder.DropTable(
                name: "tblSubscriptions");

            migrationBuilder.DropTable(
                name: "tblTelemeteryEvents");

            migrationBuilder.DropTable(
                name: "tblWallets");

            migrationBuilder.DropTable(
                name: "tblSubscriptionStatuses");

            migrationBuilder.DropTable(
                name: "tblPuzzles");

            migrationBuilder.DropTable(
                name: "tblPlayers");

            migrationBuilder.DropTable(
                name: "tblGrids");

            migrationBuilder.DropTable(
                name: "tblLeaderboards");

            migrationBuilder.DropTable(
                name: "tblDifficulties");

            migrationBuilder.DropTable(
                name: "tblTournaments");

            migrationBuilder.DropTable(
                name: "tblAgeZipBrackets");

            migrationBuilder.DropTable(
                name: "tblTournamentStatuses");

            migrationBuilder.DropTable(
                name: "tblAgeBrackets");

            migrationBuilder.DropTable(
                name: "tblZipBrackets");
        }
    }
}
