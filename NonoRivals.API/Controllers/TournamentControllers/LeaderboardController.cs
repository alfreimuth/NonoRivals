using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Managers;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaderboardController : GenericController<Leaderboard, LeaderboardManager, NonoRivalsEntities>
    {
        private readonly DbContextOptions<NonoRivalsEntities> options;

        public LeaderboardController(
            ILogger<LeaderboardController> logger,
            DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
            this.options = options;
        }

        [HttpPost("add-score")]
        public async Task<IActionResult> AddScore(AddScoreDto request)
        {
            using var dc = new NonoRivalsEntities(options);

            var row = await dc.tblLeaderboards
                .FirstOrDefaultAsync(x =>
                    x.PlayerId == request.PlayerId &&
                    x.TournamentId == request.TournamentId);

            if (row == null)
            {
                row = new tblLeaderboard
                {
                    Id = Guid.NewGuid(),
                    PlayerId = request.PlayerId,
                    TournamentId = request.TournamentId,
                    Score = request.Score
                };

                dc.tblLeaderboards.Add(row);
            }
            else
            {
                row.Score += request.Score;
            }

            await dc.SaveChangesAsync();

            return Ok(row.Score);
        }
    }

    public class AddScoreDto
    {
        public Guid PlayerId { get; set; }
        public Guid TournamentId { get; set; }
        public int Score { get; set; }
    }
}