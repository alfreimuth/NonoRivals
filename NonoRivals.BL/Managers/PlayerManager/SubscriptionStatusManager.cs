namespace NonoRivals.BL
{
    public class SubscriptionStatusManager : GenericManager<tblSubscriptionStatus>
    {
        public SubscriptionStatusManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<List<SubscriptionStatus>> LoadAsync()
        {
            try
            {
                List<SubscriptionStatus> rows = new List<SubscriptionStatus>();

                (await base.LoadAsync())
                    .ForEach(s =>
                    {
                        if (Enum.TryParse<SubscriptionStatus>(s.Description, true, out var status))
                            rows.Add(status);
                    });

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Guid> GetStatusIdAsync(SubscriptionStatus status)
        {
            try
            {
                string desc = status.ToString();

                tblSubscriptionStatus row = (await base.LoadAsync(s => s.Description == desc))
                                            .FirstOrDefault()
                                            ?? throw new Exception($"SubscriptionStatus '{desc}' not found in tblSubscriptionStatus.");

                return row.Id;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}