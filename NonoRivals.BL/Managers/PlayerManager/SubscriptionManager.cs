namespace NonoRivals.BL
{
    public class SubscriptionManager : GenericManager<tblSubscription>
    {
        private readonly SubscriptionStatusManager statusManager;

        public SubscriptionManager(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger logger)
            : base(options, logger)
        {
            statusManager = new SubscriptionStatusManager(options, logger);
        }

        public async Task<Guid> InsertAsync(Subscription subscription, bool rollback = false)
        {
            try
            {
                tblSubscription row = Map<Subscription, tblSubscription>(subscription);

                row.SubscriptionStatusId = await statusManager.GetStatusIdAsync(subscription.Status);

                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Subscription subscription, bool rollback = false)
        {
            try
            {
                tblSubscription row = Map<Subscription, tblSubscription>(subscription);

                row.SubscriptionStatusId = await statusManager.GetStatusIdAsync(subscription.Status);

                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Subscription>> LoadAsync(Guid? playerId = null)
        {
            try
            {
                List<Subscription> rows = new List<Subscription>();

                Expression<Func<tblSubscription, object>>[] includeProperties =
                [
                    x => x.Status,
                    x => x.Player
                ];

                Expression<Func<tblSubscription, bool>>? filter = null;
                if (playerId != null)
                    filter = s => s.PlayerId == playerId;

                (await base.LoadAsync(filter, includeProperties))
                    .ForEach(s =>
                    {
                        Subscription sub = Map<tblSubscription, Subscription>(s);

                        if (s.Status != null && Enum.TryParse<SubscriptionStatus>(s.Status.Description, true, out var status))
                            sub.Status = status;
                        else
                            sub.Status = SubscriptionStatus.Inactive;

                        rows.Add(sub);
                    });

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Subscription> LoadSubscriptionByIdAsync(Guid id)
        {
            try
            {
                Expression<Func<tblSubscription, object>>[] includeProperties =
                [
                    x => x.Status,
                    x => x.Player
                ];

                tblSubscription row = (await base.LoadAsync(s => s.Id == id, includeProperties)).FirstOrDefault()
                                      ?? throw new Exception("Subscription not found.");

                Subscription sub = Map<tblSubscription, Subscription>(row);

                if (row.Status != null && Enum.TryParse<SubscriptionStatus>(row.Status.Description, true, out var status))
                    sub.Status = status;
                else
                    sub.Status = SubscriptionStatus.Inactive;

                return sub;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}