using Microsoft.EntityFrameworkCore.Storage;
using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.BL.Managers.BracketManager
{
    public class ZipBracketManager
    {
        public static Guid Insert(ZipBracket entity, bool rollback = false)
        {
			try
			{
				using (NonoRivalsEntities dc = new NonoRivalsEntities())
				{
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblZipBracket row = new tblZipBracket();

					row.Id = Guid.NewGuid();
					entity.Id = row.Id;
                    row.Description = entity.Description;
					row.MinZip = entity.MinZip;
					row.MaxZip = entity.MaxZip; 
					row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds;
					dc.tblZipBrackets.Add(row); dc.SaveChanges(); 
					if (rollback) transaction.Rollback(); 
					return entity.Id;

                }
			}
			catch (Exception)
			{

				throw;
			}
        }
        public static int Update(ZipBracket entity, bool rollback = false) 
		{ 
			try 
			{ 
				using (NonoRivalsEntities dc = new NonoRivalsEntities()) 
				{ 
					IDbContextTransaction transaction = null; 
					if (rollback) transaction = dc.Database.BeginTransaction(); 
					tblZipBracket row = dc.tblZipBrackets.FirstOrDefault(b => b.Id == entity.Id);
					if (row == null) throw new Exception("Row not found"); 
					row.Description = entity.Description;
					row.MinZip = entity.MinZip; 
					row.MaxZip = entity.MaxZip; 
					row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds; 
					int results = dc.SaveChanges(); if (rollback) transaction.Rollback(); return results;
				} 
			} 
			catch
			{
				throw;
			} 
		}
        public static int Delete(Guid id, bool rollback = false) 
		{
			try 
			{ 
				using (NonoRivalsEntities dc = new NonoRivalsEntities()) 
				{
                    IDbContextTransaction transaction = null;
					if (rollback) transaction = dc.Database.BeginTransaction(); 
					tblZipBracket row = dc.tblZipBrackets.FirstOrDefault(b => b.Id == id);
					if (row == null) throw new Exception("Row not found");
					dc.tblZipBrackets.Remove(row);
					int results = dc.SaveChanges(); if (rollback) transaction.Rollback(); return results; } 
			} 
			catch 
			{ 
				throw; 
			} 
		}
        public static List<ZipBracket> Load()
		{ 
			try 
			{ 
				List<ZipBracket> list = new List<ZipBracket>();
				using (NonoRivalsEntities dc = new NonoRivalsEntities())
				{
					(from b in dc.tblZipBrackets select new 
					{ 
						b.Id, b.Description, b.MinZip, b.MaxZip, b.PlayerIds }).ToList().ForEach(entity => list.Add(new ZipBracket 
					{ 
							Id = entity.Id, Description = entity.Description, MinZip = entity.MinZip, MaxZip = entity.MaxZip, PlayerIds = entity.PlayerIds.Cast<tblPlayer>().Select(p => p.Id).ToList() }));
				}
				return list;
			} 
			catch 
			{
				throw; 
			} 
		}
        public static ZipBracket LoadById(Guid id)
		{ 
			try 
			{ 
				using (NonoRivalsEntities dc = new NonoRivalsEntities())
				{ 
					var entity = (from b in dc.tblZipBrackets where b.Id == id select new 
					{ b.Id, b.Description, b.MinZip, b.MaxZip, b.PlayerIds }).FirstOrDefault();
					if (entity == null) return null; 
					return new ZipBracket 
					{ 
						Id = entity.Id,
						Description = entity.Description,
						MinZip = entity.MinZip,
						MaxZip = entity.MaxZip,
						PlayerIds = entity.PlayerIds.Cast<tblPlayer>().Select(p => p.Id).ToList() 
					};
				} 
			} 
			catch 
			{ 
				throw; 
			} 
		}
    }
}

