using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.API.Services;
using NonoRivals.BL.Managers;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Data;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentController : GenericController<Tournament, TournamentManager, NonoRivalsEntities>
    {
        private readonly ITournamentRolloverService _tournamentRolloverService;

        public TournamentController(
            ILogger<TournamentController> logger,
            DbContextOptions<NonoRivalsEntities> options,
            ITournamentRolloverService tournamentRolloverService)
            : base(logger, options)
        {
            _tournamentRolloverService = tournamentRolloverService;
        }

        [HttpPost("process-rollover")]
        public async Task<ActionResult<TournamentRolloverResult>> ProcessRollover(CancellationToken cancellationToken)
        {
            var result = await _tournamentRolloverService.ProcessExpiredTournamentsAsync(cancellationToken);
            return Ok(result);
        }
    }
}
