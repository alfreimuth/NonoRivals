using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers.PuzzleControllers
{
    [Route("api/puzzlestorage")]
    [ApiController]
    public class PuzzleStorageController : GenericController<PuzzleStorage, PuzzleStorageManager, NonoRivalsEntities>
    {
        private readonly DbContextOptions<NonoRivalsEntities> options;

        public PuzzleStorageController(
            ILogger<PuzzleStorageController> logger,
            DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)

        {
            this.options = options;
        }

        [HttpPost("complete")]
        public async Task<IActionResult> CompletePuzzle(CompletePuzzleDto request)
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

            var puzzle = await dc.tblPuzzles
                .FirstOrDefaultAsync(p => p.Id == request.PuzzleId);

            if (puzzle != null)
            {
                puzzle.IsChecked = true;
                puzzle.PuzzleScore = request.FinalScore;
            }

            storage.CurrentScore = request.FinalScore;
            storage.IsActive = false;

            await dc.SaveChangesAsync();

            return Ok();
        }

        public class CompletePuzzleDto
        {
            public Guid PuzzleId { get; set; }
            public int FinalScore { get; set; }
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