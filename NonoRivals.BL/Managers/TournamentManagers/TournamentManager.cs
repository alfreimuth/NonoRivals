using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Entities;
using System.Linq.Expressions;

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
            IDbContextTransaction? transaction = null;

            try
            {
                using NonoRivalsEntities dc = new NonoRivalsEntities(options);

                if (rollback)
                    transaction = await dc.Database.BeginTransactionAsync();

                tblTournament row = Map<Tournament, tblTournament>(tournament);

                if (row.Id == Guid.Empty)
                    row.Id = Guid.NewGuid();

                row.TournamentStatusId = await _statusManager.GetStatusIdAsync(tournament.Status);

                dc.Set<tblTournament>().Add(row);
                await dc.SaveChangesAsync();

                if (tournament.Prizes != null && tournament.Prizes.Count > 0)
                    await _prizeSplitManager.ReplaceTournamentSplitsAsync(dc, row.Id, tournament.Prizes);

                if (rollback)
                    await transaction!.RollbackAsync();
                else if (transaction != null)
                    await transaction.CommitAsync();

                return row.Id;
            }
            catch
            {
                if (transaction != null)
                    await transaction.RollbackAsync();

                throw;
            }
        }

        public async Task<int> UpdateAsync(Tournament tournament, bool rollback = false)
        {
            IDbContextTransaction? transaction = null;

            try
            {
                using NonoRivalsEntities dc = new NonoRivalsEntities(options);

                if (rollback)
                    transaction = await dc.Database.BeginTransactionAsync();

                tblTournament row = Map<Tournament, tblTournament>(tournament);

                row.TournamentStatusId = await _statusManager.GetStatusIdAsync(tournament.Status);

                dc.Set<tblTournament>().Update(row);
                int results = await dc.SaveChangesAsync();

                if (tournament.Prizes != null && tournament.Prizes.Count > 0)
                    results += await _prizeSplitManager.ReplaceTournamentSplitsAsync(dc, tournament.Id, tournament.Prizes);

                if (rollback)
                    await transaction!.RollbackAsync();
                else if (transaction != null)
                    await transaction.CommitAsync();

                return results;
            }
            catch
            {
                if (transaction != null)
                    await transaction.RollbackAsync();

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
            catch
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
            catch
            {
                throw;
            }
        }
    }
}