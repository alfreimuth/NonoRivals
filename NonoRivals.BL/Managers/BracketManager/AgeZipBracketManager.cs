namespace NonoRivals.BL
{
    public class AgeZipBracketManager : GenericManager<tblAgeZipBracket>
    {
        public AgeZipBracketManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(AgeZipBracket ageZipBracket, bool rollback = false)
        {
            try
            {
                tblAgeZipBracket row = Map<AgeZipBracket, tblAgeZipBracket>(ageZipBracket);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(AgeZipBracket ageZipBracket, bool rollback = false)
        {
            try
            {
                tblAgeZipBracket row = Map<AgeZipBracket, tblAgeZipBracket>(ageZipBracket);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<AgeZipBracket>> LoadAsync()
        {
            try
            {
                List<AgeZipBracket> rows = new List<AgeZipBracket>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblAgeZipBracket, AgeZipBracket>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<AgeZipBracket> LoadAgeZipBracketByIdAsync(Guid id)
        {
            try
            {
                tblAgeZipBracket row = await base.LoadByIdAsync(id);
                return Map<tblAgeZipBracket, AgeZipBracket>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}