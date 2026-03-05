using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace NonoRivals.BL
{
    public class TournamentManager : GenericManager<tblTournament>
    {
        private readonly TournamentStatusManager _statusManager;
        private readonly PrizeSplitManager _prizeSplitManager;

        public TournamentManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger)
        {
            _statusManager = new TournamentStatusManager(options, logger);
            _prizeSplitManager = new PrizeSplitManager(options, logger);
        }

        public async Task<Guid> InsertAsync(Tournament tournament, bool rollback = false)
        {
            try
            {
                tblTournament row = Map<Tournament, tblTournament>(tournament);

                row.TournamentStatusId = await _statusManager.GetStatusIdAsync(tournament.Status);

                Guid id = await base.InsertAsync(row, null, rollback);

                if (tournament.Prizes != null && tournament.Prizes.Count > 0)
                    await _prizeSplitManager.ReplaceTournamentSplitsAsync(id, tournament.Prizes, rollback);

                return id;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Tournament tournament, bool rollback = false)
        {
            try
            {
                tblTournament row = Map<Tournament, tblTournament>(tournament);

                row.TournamentStatusId = await _statusManager.GetStatusIdAsync(tournament.Status);

                int results = await base.UpdateAsync(row, null, rollback);

                if (tournament.Prizes != null)
                    await _prizeSplitManager.ReplaceTournamentSplitsAsync(tournament.Id, tournament.Prizes, rollback);

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Tournament>> LoadAsync(Guid? ageZipBracketId = null)
        {
            try
            {
                List<Tournament> rows = new();

                Expression<Func<tblTournament, object>>[] includeProperties =
                [
                    t => t.Status,
                    t => t.Players
                ];

                Expression<Func<tblTournament, bool>>? filter = null;
                if (ageZipBracketId != null)
                    filter = t => t.AgeZipBracketId == ageZipBracketId;

                var entities = await base.LoadAsync(filter, includeProperties);

                foreach (var t in entities)
                {
                    Tournament model = Map<tblTournament, Tournament>(t);

                    model.Status = _statusManager.ParseStatus(t.Status);

                    model.PlayerIds = t.Players?.Select(p => p.Id).ToList() ?? new List<Guid>();

                    model.Prizes = await _prizeSplitManager.LoadByTournamentIdAsync(t.Id);

                    rows.Add(model);
                }

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Tournament> LoadTournamentByIdAsync(Guid id)
        {
            try
            {
                Expression<Func<tblTournament, object>>[] includeProperties =
                [
                    t => t.Status,
                    t => t.Players
                ];

                tblTournament row =
                    (await base.LoadAsync(t => t.Id == id, includeProperties))
                    .FirstOrDefault()
                    ?? throw new Exception("Tournament not found.");

                Tournament model = Map<tblTournament, Tournament>(row);

                model.Status = _statusManager.ParseStatus(row.Status);
                model.PlayerIds = row.Players?.Select(p => p.Id).ToList() ?? new List<Guid>();
                model.Prizes = await _prizeSplitManager.LoadByTournamentIdAsync(row.Id);

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}