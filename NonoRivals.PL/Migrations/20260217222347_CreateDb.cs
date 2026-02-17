using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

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
                    Column = table.Column<int>(type: "int", nullable: false)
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
                    Values = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    TournamentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaderboardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
