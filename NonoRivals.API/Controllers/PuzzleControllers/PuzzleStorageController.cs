using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.BL.Services.AntiCheatServices;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers.PuzzleControllers
{
    [Route("api/puzzlestorage")]
    [ApiController]
    public class PuzzleStorageController : GenericController<PuzzleStorage, PuzzleStorageManager, NonoRivalsEntities>
    {
        private readonly DbContextOptions<NonoRivalsEntities> options;
        private readonly AntiCheatServices antiCheatServices = new();
        private const int CheatSuspensionSeconds = 48 * 60 * 60;

        public PuzzleStorageController(
            ILogger<PuzzleStorageController> logger,
            DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
            this.options = options;
        }

        [HttpPost("start-telemetry")]
        public async Task<IActionResult> StartTelemetry(StartTelemetryDto request)
        {
            using var dc = new NonoRivalsEntities(options);

            var storage = await dc.tblPuzzleStorages
                .FirstOrDefaultAsync(s => s.PuzzleId == request.PuzzleId);

            if (storage == null)
                return NotFound("Puzzle storage not found.");

            var telemetry = await dc.tblTelemeteryEvents
                .FirstOrDefaultAsync(t => t.PuzzleId == request.PuzzleId);

            if (telemetry == null)
            {
                var now = DateTime.UtcNow;

                telemetry = new tblTelemeteryEvent
                {
                    Id = Guid.NewGuid(),
                    PlayerId = storage.PlayerId,
                    PuzzleId = request.PuzzleId,
                    StartTime = now,
                    EndTime = now,
                    DidCheat = false
                };

                dc.tblTelemeteryEvents.Add(telemetry);
                await dc.SaveChangesAsync();
            }

            return Ok();
        }

        [HttpPost("complete")]
        public async Task<ActionResult<CompletePuzzleResponseDto>> CompletePuzzle(CompletePuzzleDto request)
        {
            using var dc = new NonoRivalsEntities(options);

            var storage = await dc.tblPuzzleStorages
                .FirstOrDefaultAsync(s => s.PuzzleId == request.PuzzleId && s.IsActive);

            if (storage == null)
                return NotFound("Puzzle storage not found.");

            var player = await dc.tblPlayers
                .FirstOrDefaultAsync(p => p.Id == storage.PlayerId);

            if (player == null || player.TournamentId == null)
                return BadRequest("Player is not assigned to a tournament.");

            var telemetry = await GetOrCreateTelemetryAsync(dc, storage);
            telemetry.EndTime = DateTime.UtcNow;

            var difficulty = PuzzleStorageManager.ToEnum(storage.DifficultyId);
            telemetry.DidCheat = antiCheatServices.IsSolveSuspicious(
                difficulty,
                telemetry.StartTime,
                telemetry.EndTime);

            storage.CurrentScore = request.FinalScore;
            storage.IsActive = false;

            var puzzle = await dc.tblPuzzles
                .FirstOrDefaultAsync(p => p.Id == request.PuzzleId);

            if (telemetry.DidCheat)
            {
                if (puzzle != null)
                {
                    puzzle.IsChecked = true;
                    puzzle.PuzzleScore = 0;
                }

                await dc.SaveChangesAsync();

                return Ok(new CompletePuzzleResponseDto
                {
                    Success = false,
                    DidCheat = true,
                    SuspensionSeconds = CheatSuspensionSeconds,
                    Message = "puzzle completion that was too fast for the selected difficulty"
                });
            }

            var leaderboard = await dc.tblLeaderboards
                .FirstOrDefaultAsync(l =>
                    l.PlayerId == storage.PlayerId &&
                    l.TournamentId == player.TournamentId.Value);

            if (leaderboard == null)
            {
                leaderboard = new tblLeaderboard
                {
                    Id = Guid.NewGuid(),
                    PlayerId = storage.PlayerId,
                    TournamentId = player.TournamentId.Value,
                    Score = request.FinalScore
                };

                dc.tblLeaderboards.Add(leaderboard);
            }
            else
            {
                leaderboard.Score += request.FinalScore;
            }

            player.LeaderboardId = leaderboard.Id;
            player.CurrentTournamentScore = leaderboard.Score;

            if (puzzle != null)
            {
                puzzle.IsChecked = true;
                puzzle.PuzzleScore = request.FinalScore;
            }

            await dc.SaveChangesAsync();

            return Ok(new CompletePuzzleResponseDto
            {
                Success = true,
                DidCheat = false,
                SuspensionSeconds = 0
            });
        }

        [HttpPost("save-progress")]
        public async Task<IActionResult> SaveProgress(PuzzleProgressDto request)
        {
            using var dc = new NonoRivalsEntities(options);

            var storage = await dc.tblPuzzleStorages
                .FirstOrDefaultAsync(s => s.PuzzleId == request.PuzzleId);

            if (storage == null)
                return NotFound("Puzzle storage not found.");

            storage.FilledCells = request.FilledCells;
            storage.MarkedCells = request.MarkedCells;
            storage.Mistakes = request.Mistakes;
            storage.CurrentScore = request.CurrentScore;

            await dc.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("by-puzzle/{puzzleId}")]
        public async Task<ActionResult<PuzzleStorageDto>> GetByPuzzleId(Guid puzzleId)
        {
            using var dc = new NonoRivalsEntities(options);

            var storage = await dc.tblPuzzleStorages
                .FirstOrDefaultAsync(s => s.PuzzleId == puzzleId && s.IsActive);

            if (storage == null)
                return NotFound();

            return Ok(new PuzzleStorageDto
            {
                Id = storage.Id,
                PlayerId = storage.PlayerId,
                PuzzleId = storage.PuzzleId,
                DifficultyId = storage.DifficultyId,
                IsActive = storage.IsActive,
                FilledCells = storage.FilledCells ?? "",
                MarkedCells = storage.MarkedCells ?? "",
                Mistakes = storage.Mistakes,
                CurrentScore = storage.CurrentScore
            });
        }

        private static async Task<tblTelemeteryEvent> GetOrCreateTelemetryAsync(
            NonoRivalsEntities dc,
            tblPuzzleStorage storage)
        {
            var telemetry = await dc.tblTelemeteryEvents
                .FirstOrDefaultAsync(t => t.PuzzleId == storage.PuzzleId);

            if (telemetry != null)
                return telemetry;

            var now = DateTime.UtcNow;

            telemetry = new tblTelemeteryEvent
            {
                Id = Guid.NewGuid(),
                PlayerId = storage.PlayerId,
                PuzzleId = storage.PuzzleId,
                StartTime = now,
                EndTime = now,
                DidCheat = false
            };

            dc.tblTelemeteryEvents.Add(telemetry);
            return telemetry;
        }

        public class StartTelemetryDto
        {
            public Guid PuzzleId { get; set; }
        }

        public class CompletePuzzleDto
        {
            public Guid PuzzleId { get; set; }
            public int FinalScore { get; set; }
        }

        public class CompletePuzzleResponseDto
        {
            public bool Success { get; set; }
            public bool DidCheat { get; set; }
            public int SuspensionSeconds { get; set; }
            public string? Message { get; set; }
        }
    }

    public class PuzzleProgressDto
    {
        public Guid PuzzleId { get; set; }
        public string FilledCells { get; set; } = "";
        public string MarkedCells { get; set; } = "";
        public int Mistakes { get; set; }
        public int CurrentScore { get; set; }
    }

    public class PuzzleStorageDto
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid PuzzleId { get; set; }
        public int DifficultyId { get; set; }
        public bool IsActive { get; set; }
        public string FilledCells { get; set; } = "";
        public string MarkedCells { get; set; } = "";
        public int Mistakes { get; set; }
        public int CurrentScore { get; set; }
    }
}
