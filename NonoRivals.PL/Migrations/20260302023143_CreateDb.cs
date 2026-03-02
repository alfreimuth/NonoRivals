using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class CreateDb : Migration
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
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDifficulties", x => x.Id);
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
                    DifficultyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGrids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblGrids_tblDifficulties_DifficultyId",
                        column: x => x.DifficultyId,
                        principalTable: "tblDifficulties",
                        principalColumn: "Id",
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
                name: "tblCells",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GridId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Row = table.Column<int>(type: "int", nullable: false),
                    Column = table.Column<int>(type: "int", nullable: false),
                    value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCells_tblGrids_GridId",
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
                    ClueType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Values = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tblGridId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_tblClues_tblGrids_tblGridId",
                        column: x => x.tblGridId,
                        principalTable: "tblGrids",
                        principalColumn: "Id");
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
                    PlayerIds = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrizeSplitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                    TournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tblTournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_tblPrizeSplits_tblTournaments_tblTournamentId",
                        column: x => x.tblTournamentId,
                        principalTable: "tblTournaments",
                        principalColumn: "Id");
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
                    AgeBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPuzzleStorages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPuzzleStorages_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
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

            migrationBuilder.CreateTable(
                name: "tblPuzzles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsChecked = table.Column<bool>(type: "bit", nullable: false),
                    PuzzleErrors = table.Column<int>(type: "int", nullable: false),
                    PuzzleScore = table.Column<int>(type: "int", nullable: false),
                    PuzzleStorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GridId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPuzzles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPuzzles_tblGrids_GridId",
                        column: x => x.GridId,
                        principalTable: "tblGrids",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblPuzzles_tblPuzzleStorages_PuzzleStorageId",
                        column: x => x.PuzzleStorageId,
                        principalTable: "tblPuzzleStorages",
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

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("0dbc94d6-ba35-4489-98cb-a72378db4dd2"), 4, 0, "0-4" },
                    { new Guid("12de37f9-933d-41cc-9324-b86efb8c8dcf"), 76, 73, "73-76" },
                    { new Guid("187b2223-b1e7-46e8-9a47-168da75e3696"), 32, 29, "29-32" },
                    { new Guid("1df04420-19d0-4bc9-a497-388cdd28985c"), 12, 9, "9-12" },
                    { new Guid("20e56bb3-2861-4fbe-9fb4-8aac856a3f33"), 20, 17, "17-20" },
                    { new Guid("279ecc97-6a6c-4f1b-9658-caf796b5ff96"), 60, 57, "57-60" },
                    { new Guid("2c446e75-f062-412a-a10c-50d635dc3d59"), 40, 37, "37-40" },
                    { new Guid("3144e4a6-35e3-479e-8d48-ffd277cc674e"), 28, 25, "25-28" },
                    { new Guid("38c2fdcb-4bca-402d-806c-ae370d8fcc3a"), 92, 89, "89-92" },
                    { new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), 16, 13, "13-16" },
                    { new Guid("489691e4-1894-429e-ad64-6d0d929decc3"), 48, 45, "45-48" },
                    { new Guid("65041b70-20b5-4658-853a-b8940b23ed9e"), 80, 77, "77-80" },
                    { new Guid("694a7ced-6998-4930-8792-94e3baed27ff"), 36, 33, "33-36" },
                    { new Guid("73f4d5ef-2922-482a-8b0d-48e880f0fcf2"), 84, 81, "81-84" },
                    { new Guid("7c3f74f5-4411-4cc4-993f-c5e10016212e"), 68, 65, "65-68" },
                    { new Guid("853f77b9-5064-47f4-be4d-785de46df478"), 8, 5, "5-8" },
                    { new Guid("862d0d1a-72c6-45ae-92c9-59db71763b49"), 96, 93, "93-96" },
                    { new Guid("8ccb1b70-f423-4736-9fce-b4fa2ab3d8a2"), 88, 85, "85-88" },
                    { new Guid("90690e2c-c2a7-4d66-89b4-aafe86ac93f5"), 52, 49, "49-52" },
                    { new Guid("91bd2592-7b35-4549-bb6c-f2363f2a72cd"), 64, 61, "61-64" },
                    { new Guid("a64c1841-4445-4441-8ad1-5f4a3d09b857"), 72, 69, "69-72" },
                    { new Guid("c405a449-1451-47f7-9cc4-fef505c09516"), 100, 97, "97-100" },
                    { new Guid("c636a70d-67c1-4326-a657-d3406aba0b4a"), 24, 21, "21-24" },
                    { new Guid("c974d39b-93a8-4b77-8107-f5dc8b5b6bfa"), 56, 53, "53-56" },
                    { new Guid("e9029089-d900-466b-8c51-d5d7424e8072"), 44, 41, "41-44" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("40bc6fac-f6f5-4cac-bb30-56d993dce755"), "Practice" },
                    { new Guid("42df77b4-bed6-4f42-a3d1-e76a94e65a0d"), "Medium" },
                    { new Guid("50620a0e-03fc-4d48-9e65-4e55843745c1"), "Easy" },
                    { new Guid("80e35d46-bf7f-494b-9bb2-c5228bc3e928"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("143d9ea8-76ae-483c-b41c-2816aaf68dd1"), "Active" },
                    { new Guid("21aa6b44-0221-4920-97df-8ff60b7bddb3"), "Inactive" },
                    { new Guid("3823947c-6d2a-4327-a9cf-33d43ea322e6"), "Cancelled" },
                    { new Guid("5b0569c4-8a21-40e1-b563-c6d90017c48c"), "Suspended" },
                    { new Guid("611f7b86-f2b8-44d8-90c8-be98009ebd48"), "HoldingForTournament" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("003ccf20-fa34-4506-8b77-083b912743c4"), "Open" },
                    { new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8"), "Active" },
                    { new Guid("a8133aba-3c1f-47de-8cd0-f9db5673d8ed"), "Completed" },
                    { new Guid("c0f2c724-dc94-432b-8ee3-648e163c5da7"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a"), "10200-10299", 10299, 10200 },
                    { new Guid("5fd0d6ef-6168-477f-ac47-91ec30f889bf"), "11100-11199", 11199, 11100 },
                    { new Guid("66a65ae0-100b-4cad-b649-7967e42afd2b"), "10500-10599", 10599, 10500 },
                    { new Guid("6ad674eb-e871-4a17-8d02-a3a44868cc58"), "10800-10899", 10899, 10800 },
                    { new Guid("6ed7ebda-16af-4aa3-9b9b-8a7affe3fb4d"), "10300-10399", 10399, 10300 },
                    { new Guid("8a581af9-38ec-48f2-af41-6020714418bf"), "10000-10099", 10099, 10000 },
                    { new Guid("8eefc0ce-0f0b-45ef-a1e6-bd20e2093995"), "10600-10699", 10699, 10600 },
                    { new Guid("9b72a700-f1bb-4a55-b39c-dbe474573408"), "11000-11099", 11099, 11000 },
                    { new Guid("a1617296-3f61-452b-8cee-4f32c11d36b8"), "10700-10799", 10799, 10700 },
                    { new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e"), "10100-10199", 10199, 10100 },
                    { new Guid("e06e1047-f6f1-4a45-8c99-f4b14915fd98"), "10900-10999", 10999, 10900 },
                    { new Guid("e85f2a56-ddd9-4e56-933a-b3ef9e2b2722"), "10400-10499", 10499, 10400 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("04fe3c5d-08f6-4cad-bbfc-baf3dd085eb1"), new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e") },
                    { new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new Guid("853f77b9-5064-47f4-be4d-785de46df478"), new Guid("8a581af9-38ec-48f2-af41-6020714418bf") },
                    { new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new Guid("1df04420-19d0-4bc9-a497-388cdd28985c"), new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("4a15b721-cff5-4a9e-8e98-43e5a1b8e4c6"), new Guid("50620a0e-03fc-4d48-9e65-4e55843745c1") },
                    { new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), new Guid("40bc6fac-f6f5-4cac-bb30-56d993dce755") },
                    { new Guid("ef3c9fae-50c5-485a-96db-9d5ec38424db"), new Guid("42df77b4-bed6-4f42-a3d1-e76a94e65a0d") }
                });

            migrationBuilder.InsertData(
                table: "tblCells",
                columns: new[] { "Id", "Column", "GridId", "Row", "value" },
                values: new object[,]
                {
                    { new Guid("013c6f12-1b33-4ded-9594-411848319ced"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("014851da-e658-46f4-81cd-14ef245d12ec"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("024612fd-e832-4ea8-938c-35cdfd1200e5"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("03dc8a50-ebe8-40de-8c0e-04bc619b8e7b"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("05b126fb-a779-4868-b424-b5841abad79b"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("065b4066-55d9-4bba-89ee-c832c83103e5"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 0 },
                    { new Guid("0705e747-95f2-47e3-8c43-30664d757c2c"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("0a19e1af-7345-4feb-bf1f-79c479f13be8"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("0b084613-da25-4292-a290-48bdbc028116"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 0 },
                    { new Guid("0c3b3316-cf25-43bb-b8a9-c2fa8c4a5dbc"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("0d3fe2a0-bfb8-47d2-8ebe-9441b11eba33"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("123335ed-e2dd-4998-9359-11475675f63d"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("15ede2b6-3550-4a9b-a186-50d7ab5c1cb2"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("18c33c88-194a-4afa-9800-54a007997815"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("1dc80211-61ee-4f31-9173-f7f2e172c71d"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("226ce15a-bc7a-4fb2-b6ca-d8d72bb4b06a"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("241b82da-39bd-4307-bf2a-c5a628850a03"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("25e30c6d-d9c7-43cb-9b14-21ab12483dfa"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("27fd5b5d-f531-42a9-ae0f-decc1a28e86f"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("2aa25586-7f10-4620-b8b9-60d3fa6c050e"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("3783bc21-d046-4eed-8fb4-8d802bd9e556"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("3811d37e-2bef-412e-888d-95295934766c"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("41ed769d-5ce5-4e12-a792-5c6c58cd9ae1"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("42f4686e-6dd9-4239-9ccd-fa533c3d17ab"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("45986ab1-92b9-44fc-bc48-102a05dd1f95"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("460213c1-4737-436e-be81-8814ee4d2978"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("49919e70-6bc0-4441-bd2d-276d6ceb9495"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("4fde6245-8b32-440a-9f72-5a8d8a03ec17"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("5ae1911f-4b0b-4856-815a-e88dfcf906fc"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("5b752eec-2741-4f76-aed6-eb4924a2d773"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("5c1c8987-a484-497e-84cf-1a64fd62acfe"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("5e72edb7-5000-47d3-affc-8747c43fb147"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("60cbef23-1202-4de5-bcf3-fc0eafd06025"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("6609443a-fa48-4e57-b330-319d3ffe943d"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("67039aa6-e0ab-4ff4-8ee7-37ee0eaf352e"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("6acc66c3-5570-49d4-a1af-c8ebe0c24483"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("7071bda4-6d9b-4f36-abf1-d0fd8b98f33f"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 0 },
                    { new Guid("709fdf4d-616e-4057-858e-e71ecdd24140"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("73c068ae-5518-4843-b7c1-744498b2ca6f"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("7555ee06-c7c1-4c36-a820-1b0906f1a972"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 0 },
                    { new Guid("771013aa-726c-47c4-b25f-8631a270e73d"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("7739883c-1000-422a-be38-6db9d1f784ac"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("7d89b61a-6710-4d1d-9408-51ebdb449ab1"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("84553f9e-9d6f-4c57-9a62-fc6bbf62a7e0"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("8606772d-f58c-4fc1-9209-7150e8aac05a"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("863f71f0-60d3-486e-ab64-2b0b8756cb88"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 0 },
                    { new Guid("87f4675e-245f-466d-b1ca-d019b5ee8155"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("8b81b307-c0ed-4820-8f03-fe71f3d8f0a1"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("8b9db429-9bd2-4242-a416-34f5f8759a39"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("8d0b999f-c176-4ab9-81e7-08becd8f864c"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("8e15f9d1-c768-4169-bb56-20e0dfce51a9"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("8e489848-13f6-42d7-a39f-361768688d32"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("908720fa-9777-4915-88bc-5b18de212d8e"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("91de1689-d9f4-4886-adfc-9c00058318f6"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("91f8f5a6-147b-450c-95b0-bf8192699435"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("92834efd-1df2-4206-a4b9-c4c1ecb8d281"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("9465e90b-50ae-4aea-8697-30160fc6c0e9"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("988b4d00-4381-41fc-9f2e-54b5b9bda08a"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("996b9852-ab56-4c3b-af3b-42bdddd053b3"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("9b7241ef-8d01-49d5-aca9-24755ccf4054"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("9df54abf-da54-485f-8a32-03cd5c2ef0fd"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("9fb621ca-8678-4faf-a0f0-4421e6795c86"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("a41fbe7c-dd9c-4020-9fcd-5005719ac15f"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("a4a8510a-cfad-4a4b-bc43-4f7a6ddb0f0e"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("a5a1ff12-3249-4cd9-a02d-4ecd081fdbe0"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("aa63b468-e1f5-4a19-97c5-a924f3caf96c"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("ac74906b-5671-479a-818e-6ff138c4a560"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("ad2e0a0e-81ad-471e-8729-dd83ec4f7a73"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("ae348de1-f5c7-4244-b624-d0ab76134672"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("ae687247-77b3-48c6-8608-d1a78e5ce059"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 0 },
                    { new Guid("b0ffbe23-3868-4767-acdb-c1a77495907a"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 0 },
                    { new Guid("b34b7c10-1a17-4754-bb0f-7967f554120c"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("b8d832fd-53cf-47a1-a718-4a56f69e52e1"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("bad0f84e-d640-4678-ad9a-418e4570de62"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("bb80983f-dc0a-4e69-8611-8db3cc722be3"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("bd12ba9c-e7a1-464b-9ea1-0e0cf5ce2d8b"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("be0de0d0-08d5-45bf-9947-e1a944871971"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("be42beab-c5e8-46fe-b337-eaa011107e2b"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 0 },
                    { new Guid("bef2efcb-7c92-4dd5-a162-cb588cdc87f4"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("c0924e5e-5944-49e7-ac31-e470cd173573"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("c2189046-4b64-46d2-b6db-6d673dea8b6e"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("c5123172-e868-4bed-ae13-28049b492451"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("cd3638e8-62d9-4150-827b-5e6b9d13c7f0"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d037ace1-3029-4f27-a2e2-ef1dfe2032d4"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d174fd80-aa7a-44aa-85a5-aab217654121"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d67f8dc5-d40a-4c3a-888b-e8af1f243581"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 0 },
                    { new Guid("da90b047-199a-4395-bcc0-fe3b59bbeed6"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("deed6816-a2b2-4b00-96d4-f307f72e3fd2"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("df48820c-da4a-4918-b520-c6620b396653"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("e54f594a-b6b3-4421-8536-cc550c77bbb7"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("e7613313-9ca5-4314-adbb-2ab6f89edb5b"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("e8c080e2-9ad3-4cc0-a48e-a49b2b35dacd"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 0 },
                    { new Guid("e98f072e-b30c-48bf-a8b0-a6cb8e340db5"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("efdc8765-793f-4ca1-91d5-637f399b7575"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("f2460718-66fb-408d-ae9c-582c658edcf0"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("f95d35c3-6b3b-46c3-bc2b-74deb9a30f0a"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("f9632ef8-ba02-4fba-998b-f86af7be5adf"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("fa8f7560-8a6d-4d04-9517-02b3ab584508"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("fc6ec2ae-d90a-4a6b-b4b6-a39f989db6c0"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("fd73f55e-b18e-4988-a5aa-934bd3328618"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values", "tblGridId" },
                values: new object[,]
                {
                    { new Guid("00bc4336-c4c3-4366-a5db-296754e46045"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, "1", null },
                    { new Guid("074bd093-378c-4665-a2b9-b364f78d8884"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, "1", null },
                    { new Guid("0d5f259a-998d-4d41-ba9f-09c142c5e545"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, "1", null },
                    { new Guid("198c42a0-9b71-41f7-991b-9c1958aa5fc9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, "1", null },
                    { new Guid("40bac0ab-99c6-4a81-b076-59a442e4f0b9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, "1", null },
                    { new Guid("6e96c9f7-6ad7-4c79-a534-e577ec2cfbe8"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, "1", null },
                    { new Guid("8e10c5c5-d783-4e52-900e-80ae19122ba5"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, "1", null },
                    { new Guid("a5653c76-3b3b-4d2e-9657-eba5ae069857"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, "1", null },
                    { new Guid("a5e2ad96-b079-4df4-8b42-8bfc0db07bdf"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, "1", null },
                    { new Guid("a6250255-67f6-44d9-96fd-dece5efc9bed"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, "1", null },
                    { new Guid("a8561266-c6e5-4546-b1e8-1cef8ee40c8d"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, "1", null },
                    { new Guid("b5781379-ed42-4e85-9d70-789019fbb724"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, "1", null },
                    { new Guid("b8dba180-7aa4-40f1-8d6a-4c42a769da14"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, "1", null },
                    { new Guid("cb634d68-3a32-4f47-9740-ab1b21334b3d"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, "1", null },
                    { new Guid("d88ce9ec-2d78-4b90-b9d0-1a69fa9b97b2"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, "1", null },
                    { new Guid("d9dec7be-929f-4e6f-a509-2f2e463c0fb6"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, "1", null },
                    { new Guid("e3e0832e-0859-4b22-83f3-70469ecb01dd"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, "1", null },
                    { new Guid("ecfa3703-085c-492d-852b-63c4f3a6390f"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, "1", null },
                    { new Guid("f46d952b-ab57-4cd9-beb9-a7826e856fb9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, "1", null },
                    { new Guid("f9b733c6-33fa-4cea-9d0e-36e24f377776"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, "1", null }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("0837edbd-1a88-4d0f-8419-b5ebb69da592"), 40, new Guid("c636a70d-67c1-4326-a657-d3406aba0b4a"), new Guid("04fe3c5d-08f6-4cad-bbfc-baf3dd085eb1"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e"), "hashed" },
                    { new Guid("29962416-9cad-499c-a2b0-e4af25a0c424"), 15, new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("8a581af9-38ec-48f2-af41-6020714418bf"), "hashed" },
                    { new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), 26, new Guid("3144e4a6-35e3-479e-8d48-ffd277cc674e"), new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PlayerIds", "PoolValue", "PrizeSplitId", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("147d5fff-9727-431a-a250-9a15c5de9b4f"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8873), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8885), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8883), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") },
                    { new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new DateTime(2026, 3, 1, 21, 31, 41, 330, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(7569), 10000000, new Guid("00000000-0000-0000-0000-000000000000"), 0m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(7070), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") },
                    { new Guid("8288671b-d239-4bfb-9743-9cd3004b0e27"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8890), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8893), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8892), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId", "tblTournamentId" },
                values: new object[,]
                {
                    { new Guid("a1e1c033-78a2-481c-9f41-e3e8fe65cf4e"), 5m, 3, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null },
                    { new Guid("adc6ff6b-4e28-4864-98c6-70275e2552a7"), 10m, 2, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null },
                    { new Guid("b1c6beac-2d76-44ef-8e04-c1842d1f3ab2"), 45m, 1, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("b4141654-53af-47a7-be40-281d261fc9ae"), new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("7a323cd9-a50d-4e29-a2f6-7414b42e47d2"), true, new DateTime(2026, 3, 2, 2, 31, 41, 351, DateTimeKind.Utc).AddTicks(2811), null, null, new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), new DateTime(2026, 2, 1, 21, 31, 41, 351, DateTimeKind.Local).AddTicks(3756), new Guid("143d9ea8-76ae-483c-b41c-2816aaf68dd1") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("7215a6b2-36b0-4b62-bfac-3df1720fe33d"), 50.0, new DateTime(2026, 3, 1, 21, 31, 41, 348, DateTimeKind.Local).AddTicks(2359), 200.0, 10.0, new Guid("29962416-9cad-499c-a2b0-e4af25a0c424") },
                    { new Guid("f2034260-c8f8-4343-8993-663e1972042d"), 100.0, new DateTime(2026, 3, 1, 21, 31, 41, 348, DateTimeKind.Local).AddTicks(1793), 500.0, 20.0, new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("c120844a-ad68-49ec-a1b7-771b0fc22ac8"), new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), false, 0, 10, new Guid("b4141654-53af-47a7-be40-281d261fc9ae") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("221625f7-b887-4e15-a025-8707f07450a8"), false, new DateTime(2026, 3, 1, 21, 31, 41, 375, DateTimeKind.Local).AddTicks(41), new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), new Guid("c120844a-ad68-49ec-a1b7-771b0fc22ac8"), new DateTime(2026, 3, 1, 21, 26, 41, 374, DateTimeKind.Local).AddTicks(9544) });

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId",
                table: "tblAgeZipBrackets",
                column: "AgeBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_ZipBracketId",
                table: "tblAgeZipBrackets",
                column: "ZipBracketId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCells_GridId_Row_Column",
                table: "tblCells",
                columns: new[] { "GridId", "Row", "Column" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblClues_GridId_ClueType_Index",
                table: "tblClues",
                columns: new[] { "GridId", "ClueType", "Index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblClues_tblGridId",
                table: "tblClues",
                column: "tblGridId");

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
                name: "IX_tblPrizeSplits_tblTournamentId",
                table: "tblPrizeSplits",
                column: "tblTournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPrizeSplits_TournamentId",
                table: "tblPrizeSplits",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_GridId",
                table: "tblPuzzles",
                column: "GridId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_PuzzleStorageId",
                table: "tblPuzzles",
                column: "PuzzleStorageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PlayerId",
                table: "tblPuzzleStorages",
                column: "PlayerId",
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
                name: "tblCells");

            migrationBuilder.DropTable(
                name: "tblClues");

            migrationBuilder.DropTable(
                name: "tblPrizeSplits");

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
                name: "tblGrids");

            migrationBuilder.DropTable(
                name: "tblPuzzleStorages");

            migrationBuilder.DropTable(
                name: "tblDifficulties");

            migrationBuilder.DropTable(
                name: "tblPlayers");

            migrationBuilder.DropTable(
                name: "tblLeaderboards");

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
