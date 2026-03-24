namespace NonoRivals.BL
{
    public class TournamentStatusManager : GenericManager<tblTournamentStatus>
    {
        public TournamentStatusManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> GetStatusIdAsync(TournamentStatus status)
        {
            try
            {
                string desc = status.ToString();

                tblTournamentStatus row =
                    (await base.LoadAsync(s => s.Description == desc))
                    .FirstOrDefault()
                    ?? throw new Exception($"TournamentStatus '{desc}' not found in tblTournamentStatus.");

                return row.Id;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public TournamentStatus ParseStatus(tblTournamentStatus? statusRow)
        {
            if (statusRow?.Description == null)
                return TournamentStatus.Open;

            if (Enum.TryParse<TournamentStatus>(statusRow.Description, true, out var status))
                return status;

            return TournamentStatus.Open;
        }
    }
}