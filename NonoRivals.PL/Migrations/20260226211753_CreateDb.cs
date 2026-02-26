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
                        onDelete: ReferentialAction.Cascade);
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
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblAgeZipBrackets_tblZipBrackets_ZipBracketId",
                        column: x => x.ZipBracketId,
                        principalTable: "tblZipBrackets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    AgeZipBracketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                        onDelete: ReferentialAction.Restrict);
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
                        onDelete: ReferentialAction.Restrict);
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
                    { new Guid("160b36bc-bc5b-4d40-9355-ee9b0c7937c4"), 44, 41, "41-44" },
                    { new Guid("161c48d0-eee1-4f71-89cc-c21830844a23"), 20, 17, "17-20" },
                    { new Guid("18e35c8e-f9c5-4fad-b910-6ad6a6c3ee11"), 52, 49, "49-52" },
                    { new Guid("21bfd745-b6cc-4b8c-8e69-31b2b3ab4d23"), 56, 53, "53-56" },
                    { new Guid("28f3039e-5ff5-4cdd-aaf1-2770b64d45fc"), 72, 69, "69-72" },
                    { new Guid("2cb5c5fc-11f2-4cd2-a3f0-c5c18ec3e4df"), 8, 5, "5-8" },
                    { new Guid("2f8e2b19-5060-4358-830e-feefef7b6d0c"), 88, 85, "85-88" },
                    { new Guid("341dd220-7df8-4721-bdcd-7e7489d112f2"), 16, 13, "13-16" },
                    { new Guid("614684e6-6278-48cd-89df-6ce7aee3445e"), 68, 65, "65-68" },
                    { new Guid("65bfc4b6-dd5f-42d8-980b-6dd06e9f1d93"), 4, 0, "0-4" },
                    { new Guid("795d567c-779f-4eab-b2a6-a84ba55d1629"), 40, 37, "37-40" },
                    { new Guid("841a4794-99bf-4dc1-a9f6-a5b235551285"), 60, 57, "57-60" },
                    { new Guid("8c75fb44-5995-4434-9976-86eebd93b80c"), 84, 81, "81-84" },
                    { new Guid("986af2d2-1dad-4bc8-8fa8-891d97a66c77"), 76, 73, "73-76" },
                    { new Guid("9f0248e8-f132-4a58-adbe-5a79d9ed674a"), 48, 45, "45-48" },
                    { new Guid("bf981eac-3998-404d-8387-c1e86c3be4ba"), 80, 77, "77-80" },
                    { new Guid("c3c77f17-1738-4a3d-a6f5-bf93af104ae4"), 28, 25, "25-28" },
                    { new Guid("c6b8735c-31e1-458f-96e5-d94c5a284d2c"), 24, 21, "21-24" },
                    { new Guid("d1e24920-aa0f-46b7-856a-617dd8b87c3a"), 12, 9, "9-12" },
                    { new Guid("d6c14013-4753-40b5-867e-4e05b2c07285"), 32, 29, "29-32" },
                    { new Guid("db6f2aba-71f9-4c6a-bb9c-519382999a8e"), 64, 61, "61-64" },
                    { new Guid("dca6732d-c60a-44ed-be56-a4c6b6b8d189"), 100, 97, "97-100" },
                    { new Guid("ea840afc-2038-4925-8318-6551817d9f76"), 92, 89, "89-92" },
                    { new Guid("ef9d5120-37b4-414b-931f-ddbc3d225418"), 96, 93, "93-96" },
                    { new Guid("f7fdc9b4-d744-4d66-bdc0-0054f0eb4bea"), 36, 33, "33-36" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("1c5a3b5e-ff7d-4908-b900-96363bde0755"), "Easy" },
                    { new Guid("1ef0c709-3ce5-499c-ae2f-c45c4864147e"), "Medium" },
                    { new Guid("2a4aa6ac-0022-48ac-b59d-169755052242"), "Practice" },
                    { new Guid("9bbb7140-88fb-4bf0-a017-f6c1eaae4c54"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("11b278c8-1d11-4535-b741-30a08baff672"), "Inactive" },
                    { new Guid("68f93960-44c6-4ea9-b79f-df1ccfc5460b"), "Suspended" },
                    { new Guid("9f4f61f3-edf9-40c8-ac4a-eba7782c8445"), "HoldingForTournament" },
                    { new Guid("f34dd17d-5f81-4d7e-ace2-72d487a77721"), "Cancelled" },
                    { new Guid("ffc19392-e82a-4dba-ae34-5862702b9d48"), "Active" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0c4e0fec-3d48-4376-8734-5dcbc1f3a0ea"), "Cancelled" },
                    { new Guid("881b277e-21bf-4731-b8c4-28e956ebf088"), "Completed" },
                    { new Guid("c2103872-a924-4752-80f6-f9a42f0ebe4d"), "Active" },
                    { new Guid("eee3c1be-7444-4fe1-b95a-ab4c5a5f504c"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("19eea64f-0a1f-42ed-a91f-5e1f40c73c09"), "10200-10299", 10299, 10200 },
                    { new Guid("3850e51b-7e4d-4943-920d-d93af59ccdd5"), "10000-10099", 10099, 10000 },
                    { new Guid("4e24993f-c6c4-443a-8b71-2943c5bb8a6a"), "11000-11099", 11099, 11000 },
                    { new Guid("5028a621-1b4d-4743-ab35-2b65ec5fef54"), "10300-10399", 10399, 10300 },
                    { new Guid("51cb91bf-0bd5-467a-be06-79c28c5c4732"), "10900-10999", 10999, 10900 },
                    { new Guid("6462aacd-ca3d-47ba-abb7-532c21b3800f"), "10100-10199", 10199, 10100 },
                    { new Guid("8e93829b-743e-4d16-8434-8306f5eb784b"), "10700-10799", 10799, 10700 },
                    { new Guid("a17d3b31-77ee-42bf-946b-af0a199d1fa3"), "11100-11199", 11199, 11100 },
                    { new Guid("e019388e-09ee-48ca-9e1d-7cc513fb61f6"), "10400-10499", 10499, 10400 },
                    { new Guid("e81c1649-283d-486d-8a50-6adb0398278c"), "10600-10699", 10699, 10600 },
                    { new Guid("ec136520-8b85-4e88-b0fd-92ba3521c25e"), "10800-10899", 10899, 10800 },
                    { new Guid("fa4db3d0-5b79-41dc-b25d-c0198d2902e1"), "10500-10599", 10599, 10500 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("061635ba-2a1c-47db-b564-47c8b2e0a3c1"), new Guid("2cb5c5fc-11f2-4cd2-a3f0-c5c18ec3e4df"), new Guid("3850e51b-7e4d-4943-920d-d93af59ccdd5") },
                    { new Guid("0ae80054-effb-4f0e-b44a-0c3248da5d99"), new Guid("341dd220-7df8-4721-bdcd-7e7489d112f2"), new Guid("6462aacd-ca3d-47ba-abb7-532c21b3800f") },
                    { new Guid("957913cf-06b2-4f86-aa8b-aa65153f5e06"), new Guid("d1e24920-aa0f-46b7-856a-617dd8b87c3a"), new Guid("19eea64f-0a1f-42ed-a91f-5e1f40c73c09") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[] { new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), new Guid("2a4aa6ac-0022-48ac-b59d-169755052242") });

            migrationBuilder.InsertData(
                table: "tblCells",
                columns: new[] { "Id", "Column", "GridId", "Row", "value" },
                values: new object[,]
                {
                    { new Guid("022b07e8-2f8c-4642-9614-69c67b4a3f3d"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("02ba9e07-0d53-4f1e-8be9-c5acf8328bae"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("0462f7f9-99dd-45c8-8b23-37694e1db058"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("0546e9a8-8a91-4024-8998-4c5075287b21"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("0949d6f2-106e-493d-afcf-aff82efd378b"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("0a8a3f59-e0ae-4219-80b9-2f1769f0e168"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("0c685a38-d3c8-4a4d-baac-52a197286d08"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 0 },
                    { new Guid("0fc63ad2-9e10-449c-9960-96fea1f997d1"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 0 },
                    { new Guid("0ff0c84a-8c7f-4915-beef-8607b22ee257"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("100a291e-3947-4eff-bb2a-aa13a96179bd"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("16b57b2a-4adf-4e38-8b2b-e7f8f04424f1"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("1778510d-8533-4d02-817b-9018525938b4"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("1d936c3a-8c13-4190-8fc1-5b57f73fed66"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("1f006137-4b69-4387-9a8f-a0756a310ce0"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("1f8afaf3-9aa7-4ad1-942a-2a913520ce9e"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("2158362b-7d43-4c02-a7d0-70ed7c5f4155"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("2261eeae-8c43-48a2-9578-c7e88e766bd4"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("22736e38-af21-41b6-98f4-07902bb42e90"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("23e95a7d-df25-4f18-87d9-419e6fd7c82c"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("26936c06-4c9f-46bf-ba4e-9352e1c4bc5b"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("2768a4d5-dcd2-4b6f-a06c-7bfed0d3a79a"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("2d2b76d0-e2dc-4fc0-bbed-4eb404a73214"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("3424d3d5-872a-4ca6-ad8d-6e0df599cd88"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("37f471c4-d86d-403a-b1d2-f4ca6cc3ea39"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("38cd17f9-0a6c-42ae-8baa-d7c7e66cace3"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("3a6d0419-6601-43c3-a6cd-eb5e7db08018"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 0 },
                    { new Guid("3a967822-b00c-497a-af12-aa90db38c1ee"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 0 },
                    { new Guid("3b678040-087c-4a06-9424-c0effe2e8e57"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("3c3ec47b-4276-4370-a902-c99e0ce0be8e"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("3d8c41f1-275e-4986-9ab7-521305988b3b"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("3ef8b59e-6fc6-4005-865b-4ecbe732d49b"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("405b2f0d-d090-4a08-aa08-3255a047bb4e"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("41b87b4a-e04b-4afb-96fb-8271e1b62b68"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("44b9dcb1-853f-4b05-97ee-94a87645d636"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("4a7ba8be-ec9a-4b5b-943c-256ab7e1d23d"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("523a93df-b8b0-4860-bf68-ae1c654645df"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("54e48248-c781-42b7-97f5-cae7b9e43fcb"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("55feafc3-b026-43a9-93b6-d0639efff337"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("586bcc22-8cbb-4da9-8d7e-eac65b0c3915"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("58883b78-a6a3-40fc-8f92-9565825a4d50"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("59518fcd-6f2b-4f8d-9953-de88e454ce7a"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("5f3e938a-0c01-491d-8c6d-5fcb74e888d7"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("608593a2-d3c7-4438-bd7d-07176d34b76f"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("6292b38d-f173-4c30-a3f6-01165ddeee80"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("63c87d4a-c8b0-41e9-8021-650e70924c0d"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("6461a69b-da07-46a6-918f-0b5070b2b69f"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("6748c4e9-be4b-4873-80e1-bd1d4f69c049"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("67bf3da4-9054-445d-9e5f-2b9b018e4a0b"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("685fe807-0175-471c-93cf-1bc8991a5ead"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("6d0f83cc-e079-4c2b-b209-0a0e0afcc4f8"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 0 },
                    { new Guid("6f48c311-f93e-49d6-954d-fd623e3bb6d7"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 0 },
                    { new Guid("71f9b63b-8575-4033-a5ec-c839ceadc4c5"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("74d496d6-348e-42fc-b8c7-45e0ebbe7939"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("76c34ba5-b038-4a1f-964c-72921bd5b223"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("77e6343d-ae40-41a2-b8c9-de09f53be8ac"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("7b9b4d54-69f9-4966-8b81-de7fcc2d73fd"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("7c84188e-14d3-44b6-ac42-1461af1fd248"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("7f5c208d-bdc7-46be-b8db-79e48dbb1d72"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 0 },
                    { new Guid("82fe7617-09e4-44ce-8200-fab196458f31"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("8ccd72d2-4355-4296-9070-78f1e97f8dba"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("8e97d490-0726-4855-9030-cfe7c538ad3e"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("8f70ca09-015b-490e-8d51-72b590785f8b"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("91a04209-ec55-41c2-83af-64e6bcb1ae22"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("925b9805-5952-4cdd-baba-5ccd823ec6b5"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("948a3a87-b4a7-4335-be14-2ca642e0f414"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("96df2d31-fba4-473e-9916-4004aff46c62"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("98cd6105-977c-47ee-817e-2d221c903699"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("9ffe7784-56ae-463a-b5d5-9cc6eda4a2fb"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("a33e084d-5dcb-47b5-a3af-a99d1c694590"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("a530a911-5cdb-4b90-8b13-57e4195201aa"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("a89257ef-9f7b-4de2-911a-961cb632d69d"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("b539311f-b779-4299-91e2-683498429dbe"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("b62bc1d6-dc91-45f1-93f8-349a289aa0b7"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("b654a89a-a5a9-4159-9622-d54769ee6712"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("b987db62-a160-4f06-a492-fa8f01c8d8f2"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("ba88feac-3e1e-4df6-a45a-7725768acb4f"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("bb0a480b-ed7f-4506-8fcd-db79ced3948e"), 9, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("bb7619c2-669c-41e5-83a2-5c4f26b96f8d"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("bd48ff84-9388-4bec-9cf9-b601ed724785"), 8, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, 1 },
                    { new Guid("bef57292-398e-4723-bc33-0ca14f2daee8"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("befbc5c1-25df-4644-b9f4-0a96ecc033b6"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("c0909575-3ef0-4ddf-8c4e-657ad627f955"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, 1 },
                    { new Guid("c0a9b3ff-fddc-4944-ab95-d2500aa85454"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("c716cb89-37f7-4c4b-ad4e-912c0b759925"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, 1 },
                    { new Guid("c8f79206-e977-4590-bb1b-d333edfbf258"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 1 },
                    { new Guid("ce38a125-4cad-45ab-93a4-6a9fe612e245"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 0 },
                    { new Guid("d1dc3560-4848-453c-87e0-0d604416a434"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("e16f07a3-6cb3-4158-8225-bf3485e3cb2b"), 0, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("e4dadc29-d7b2-4dea-8d5a-1952c72d8be6"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 1 },
                    { new Guid("e61c175d-ed87-4f33-95e7-a03ba15ce0b8"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("e62bfbe1-6ac4-4c06-8a26-9c97653e4ed2"), 7, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("e6b0d302-1b30-410a-8caa-45462a68a189"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, 0 },
                    { new Guid("e7a22bf9-56c3-449b-9cd2-4713d45ec2fd"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("ea29d79a-a8a1-4030-ad82-127e909c6b1e"), 5, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, 1 },
                    { new Guid("f5a7d971-2359-4c47-8b26-ace646ca4dbf"), 6, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 },
                    { new Guid("f85b4ee7-b931-4c46-940a-9d55d443866f"), 1, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, 1 },
                    { new Guid("f87b41d2-3cd4-4807-8bae-49703653cb6d"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, 0 },
                    { new Guid("f8e9eba6-43cd-41ea-8b2d-8764e448b0a0"), 2, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, 1 },
                    { new Guid("f8fdad80-5749-4ced-b692-c4fef950c97d"), 3, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, 1 },
                    { new Guid("fbacee7f-b464-4223-997e-44ec9e8df56e"), 4, new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values", "tblGridId" },
                values: new object[,]
                {
                    { new Guid("08a0d05a-8b0b-48b6-982a-028ab19d7186"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, "1", null },
                    { new Guid("3991fb47-c2ed-4e5b-8b0e-76461bb427d0"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, "1", null },
                    { new Guid("5237bdb3-72c6-438b-8cdd-c608ae20d73e"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, "1", null },
                    { new Guid("5530bd41-3390-4765-91cb-987e7687c46f"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, "1", null },
                    { new Guid("5f4d5841-5deb-4d64-8113-d05d868fa5fe"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 3, "1", null },
                    { new Guid("6a8f3bac-7336-4a66-9952-0e6c996ba936"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, "1", null },
                    { new Guid("815c3020-77c4-492c-b574-425206ab1301"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 7, "1", null },
                    { new Guid("86141644-6f6f-4926-a60f-aafeb5cbefb0"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, "1", null },
                    { new Guid("864d0437-62f4-412c-8907-d14b2e341364"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, "1", null },
                    { new Guid("8ae4fd08-e863-4e16-8348-f8d733c3120f"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 6, "1", null },
                    { new Guid("96b62eb9-ae7d-4f07-b3a3-daf971dbb120"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, "1", null },
                    { new Guid("9a8a2a6e-6567-4ec2-aa5b-b9127e243ce7"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, "1", null },
                    { new Guid("9b80c01a-d7a0-4b82-9983-62d8ef1e3207"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 1, "1", null },
                    { new Guid("9fc5681b-3d85-4c9d-bbee-6007eb4fc3c0"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, "1", null },
                    { new Guid("a779b7ce-16ee-46a7-b56c-bad31c52a1bd"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 5, "1", null },
                    { new Guid("b11d3261-3aa5-4f11-bbbd-8e246725facd"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 9, "1", null },
                    { new Guid("be3f9bbf-7815-4850-baa9-00a83bfcb7ac"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 8, "1", null },
                    { new Guid("d6724677-07c8-4478-a4e1-8998cd3c157d"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 2, "1", null },
                    { new Guid("e35b8f21-be4b-4bde-bf5e-850705cd90f1"), "Row", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 4, "1", null },
                    { new Guid("faff67d0-e6a8-4395-9e77-b80ea06ac774"), "Column", new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), 0, "1", null }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("97f205f1-4d76-4899-afcf-5d98f8458cdc"), 26, new Guid("c3c77f17-1738-4a3d-a6f5-bf93af104ae4"), new Guid("957913cf-06b2-4f86-aa8b-aa65153f5e06"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("19eea64f-0a1f-42ed-a91f-5e1f40c73c09"), "hashed" },
                    { new Guid("9ae75aa0-9b76-4351-b8e6-6c2d713a6203"), 15, new Guid("341dd220-7df8-4721-bdcd-7e7489d112f2"), new Guid("061635ba-2a1c-47db-b564-47c8b2e0a3c1"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("3850e51b-7e4d-4943-920d-d93af59ccdd5"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PlayerIds", "PoolValue", "PrizeSplitId", "StartDate", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("635605a2-a50f-475d-8e78-f979b9eee7b2"), new Guid("061635ba-2a1c-47db-b564-47c8b2e0a3c1"), new DateTime(2026, 2, 26, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5078), new DateTime(2026, 3, 12, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5083), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 2, 26, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5081), new Guid("c2103872-a924-4752-80f6-f9a42f0ebe4d") },
                    { new Guid("e4407b2a-d858-4a02-9764-732e43e03f30"), new Guid("957913cf-06b2-4f86-aa8b-aa65153f5e06"), new DateTime(2026, 2, 26, 16, 17, 51, 590, DateTimeKind.Local).AddTicks(3796), new DateTime(2026, 3, 12, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(3314), 10000000, new Guid("00000000-0000-0000-0000-000000000000"), 0m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 2, 26, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(2603), new Guid("c2103872-a924-4752-80f6-f9a42f0ebe4d") },
                    { new Guid("f39ec48d-5178-4918-a648-cef9b89da0de"), new Guid("061635ba-2a1c-47db-b564-47c8b2e0a3c1"), new DateTime(2026, 2, 26, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5056), new DateTime(2026, 3, 12, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5071), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 2, 26, 16, 17, 51, 594, DateTimeKind.Local).AddTicks(5068), new Guid("c2103872-a924-4752-80f6-f9a42f0ebe4d") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId", "tblTournamentId" },
                values: new object[,]
                {
                    { new Guid("399526a6-65f7-4e04-a834-79cbd4e91282"), 45m, 1, new Guid("e4407b2a-d858-4a02-9764-732e43e03f30"), null },
                    { new Guid("5f396f91-c770-4912-b5c9-a019d04b545b"), 5m, 3, new Guid("e4407b2a-d858-4a02-9764-732e43e03f30"), null },
                    { new Guid("cbfa2819-26e7-4632-84f7-3d55b871738f"), 10m, 2, new Guid("e4407b2a-d858-4a02-9764-732e43e03f30"), null }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("482a11cd-37da-49f9-98b0-e21a8fe7c6e2"), new Guid("97f205f1-4d76-4899-afcf-5d98f8458cdc") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("50acc5d4-1600-49d9-bc01-dc014645bd5e"), true, new DateTime(2026, 2, 26, 21, 17, 51, 620, DateTimeKind.Utc).AddTicks(1513), null, null, new Guid("97f205f1-4d76-4899-afcf-5d98f8458cdc"), new DateTime(2026, 1, 26, 16, 17, 51, 620, DateTimeKind.Local).AddTicks(3676), new Guid("ffc19392-e82a-4dba-ae34-5862702b9d48") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("9e86987f-dda1-4325-88e2-cedf16709c3b"), 100.0, new DateTime(2026, 2, 26, 16, 17, 51, 614, DateTimeKind.Local).AddTicks(3127), 500.0, 20.0, new Guid("97f205f1-4d76-4899-afcf-5d98f8458cdc") },
                    { new Guid("abb1ea2b-9f68-400d-9172-608e4ceb1139"), 50.0, new DateTime(2026, 2, 26, 16, 17, 51, 614, DateTimeKind.Local).AddTicks(3631), 200.0, 10.0, new Guid("9ae75aa0-9b76-4351-b8e6-6c2d713a6203") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("80f601e3-96d7-461d-a5a1-4c0bd5b0a302"), new Guid("c3ab2a6e-f6ec-4600-a846-fddcd50bdf81"), false, 0, 10, new Guid("482a11cd-37da-49f9-98b0-e21a8fe7c6e2") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("c7b0be94-73ed-4c1f-822b-5cd36cd31bc9"), false, new DateTime(2026, 2, 26, 16, 17, 51, 646, DateTimeKind.Local).AddTicks(1066), new Guid("97f205f1-4d76-4899-afcf-5d98f8458cdc"), new Guid("80f601e3-96d7-461d-a5a1-4c0bd5b0a302"), new DateTime(2026, 2, 26, 16, 12, 51, 646, DateTimeKind.Local).AddTicks(544) });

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
