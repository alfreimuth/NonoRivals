namespace NonoRivals.BL
{
    public class ZipBracketManager : GenericManager<tblZipBracket>
    {
        public ZipBracketManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(ZipBracket zipBracket, bool rollback = false)
        {
            try
            {
                tblZipBracket row = Map<ZipBracket, tblZipBracket>(zipBracket);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(ZipBracket zipBracket, bool rollback = false)
        {
            try
            {
                tblZipBracket row = Map<ZipBracket, tblZipBracket>(zipBracket);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ZipBracket>> LoadAsync()
        {
            try
            {
                List<ZipBracket> rows = new List<ZipBracket>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblZipBracket, ZipBracket>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ZipBracket> LoadZipBracketByIdAsync(Guid id)
        {
            try
            {
                tblZipBracket row = await base.LoadByIdAsync(id);
                return Map<tblZipBracket, ZipBracket>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}