namespace NonoRivals.BL
{
    public class WalletManager : GenericManager<tblWallet>
    {
        public WalletManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(Wallet wallet, bool rollback = false)
        {
            try
            {
                tblWallet row = Map<Wallet, tblWallet>(wallet);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Wallet wallet, bool rollback = false)
        {
            try
            {
                tblWallet row = Map<Wallet, tblWallet>(wallet);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Wallet>> LoadAsync()
        {
            try
            {
                List<Wallet> rows = new List<Wallet>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblWallet, Wallet>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Wallet> LoadWalletByIdAsync(Guid id)
        {
            try
            {
                tblWallet row = await base.LoadByIdAsync(id);
                return Map<tblWallet, Wallet>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Wallet> LoadWalletByPlayerIdAsync(Guid playerId)
        {
            try
            {
                tblWallet row = (await base.LoadAsync(w => w.PlayerId == playerId)).FirstOrDefault()!;
                return Map<tblWallet, Wallet>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}