using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.BL
{
    public class AgeBracketManager : GenericManager<tblAgeBracket>
    {
        public AgeBracketManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        #region Insert

        public async Task<Guid> InsertAsync(AgeBracket ageBracket, bool rollback = false)
        {
            try
            {
                tblAgeBracket row = Map<AgeBracket, tblAgeBracket>(ageBracket);

                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Update

        public async Task<int> UpdateAsync(AgeBracket ageBracket, bool rollback = false)
        {
            try
            {
                tblAgeBracket row = Map<AgeBracket, tblAgeBracket>(ageBracket);

                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Delete

        public async Task<int> DeleteAsync(Guid id, bool rollback = false)
        {
            try
            {
                return await base.DeleteAsync(id, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Load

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

        #endregion

        #region LoadById

        public async Task<AgeBracket> LoadByIdAsync(Guid id)
        {
            try
            {
                tblAgeBracket row = await base.LoadByIdAsync(id);
                return Map<tblAgeBracket, AgeBracket>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}