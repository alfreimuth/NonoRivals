namespace NonoRivals.BL
{
    public class PlayerManager : GenericManager<tblPlayer>
    {
        public PlayerManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Player>> LoadAsync()
        {
            try
            {
                List<Player> rows = new List<Player>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblPlayer, Player>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Player> LoadPlayerByIdAsync(Guid id)
        {
            try
            {
                tblPlayer row = await base.LoadByIdAsync(id);
                return Map<tblPlayer, Player>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}