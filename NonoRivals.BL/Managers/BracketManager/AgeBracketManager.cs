namespace NonoRivals.BL
{
    public class AgeBracketManager : GenericManager<tblAgeBracket>
    {
        public AgeBracketManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(AgeBracket ageBracket, bool rollback = false)
        {
            try
            {
                tblAgeBracket row = Map<AgeBracket, tblAgeBracket>(ageBracket);

                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(AgeBracket ageBracket, bool rollback = false)
        {
            try
            {
                tblAgeBracket row = Map<AgeBracket, tblAgeBracket>(ageBracket);

                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<AgeBracket>> LoadAsync()
        {
            try
            {
                List<AgeBracket> rows = new List<AgeBracket>();

                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblAgeBracket, AgeBracket>(e)));

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<AgeBracket> LoadAgeBracketByIdAsync(Guid id)
        {
            tblAgeBracket row = await base.LoadByIdAsync(id);
            return Map<tblAgeBracket, AgeBracket>(row);
        }
    }
}