using Microsoft.EntityFrameworkCore.Storage;
using NonoRivals.BL.Models.Brackets;

public static class AgeZipBracketManager
{
    public static Guid Insert(AgeZipBracket entity, bool rollback = false)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                IDbContextTransaction transaction = null;
                if (rollback) transaction = dc.Database.BeginTransaction();

                tblAgeZipBracket row = new tblAgeZipBracket();

                
                row.Id = Guid.NewGuid();
                entity.Id = row.Id;

                row.AgeBracketId = entity.AgeBracketId;
                row.ZipBracketId = entity.ZipBracketId;
                row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds;

                dc.tblAgeZipBrackets.Add(row);
                dc.SaveChanges();

                if (rollback) transaction.Rollback();

                return entity.Id;
            }
        }
        catch
        {
            throw;
        }
    }

    public static int Update(AgeZipBracket entity, bool rollback = false)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                IDbContextTransaction transaction = null;
                if (rollback) transaction = dc.Database.BeginTransaction();

                tblAgeZipBracket row = dc.tblAgeZipBrackets
                    .FirstOrDefault(a => a.Id == entity.Id);

                if (row == null)
                    throw new Exception("Row not found");

                row.AgeBracketId = entity.AgeBracketId;
                row.ZipBracketId = entity.ZipBracketId;
                row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds;

                int results = dc.SaveChanges();

                if (rollback) transaction.Rollback();

                return results;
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

                tblAgeZipBracket row = dc.tblAgeZipBrackets
                    .FirstOrDefault(a => a.Id == id);

                if (row == null)
                    throw new Exception("Row not found");

                dc.tblAgeZipBrackets.Remove(row);
                int results = dc.SaveChanges();

                if (rollback) transaction.Rollback();

                return results;
            }
        }
        catch
        {
            throw;
        }
    }

    public static List<AgeZipBracket> Load()
    {
        try
        {
            List<AgeZipBracket> list = new List<AgeZipBracket>();

            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                (from a in dc.tblAgeZipBrackets
                 select new
                 {
                     a.Id,
                     a.AgeBracketId,
                     a.ZipBracketId,
                     a.PlayerIds
                 })
                .ToList()
                .ForEach(entity => list.Add(new AgeZipBracket
                {
                    Id = entity.Id,
                    AgeBracketId = entity.AgeBracketId,
                    ZipBracketId = entity.ZipBracketId,
                    PlayerIds = entity.PlayerIds.Cast<tblPlayer>().Select(p => p.Id).ToList()
                }));
            }

            return list;
        }
        catch
        {
            throw;
        }
    }

    public static AgeZipBracket LoadById(Guid id)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                var entity = (from a in dc.tblAgeZipBrackets
                              where a.Id == id
                              select new
                              {
                                  a.Id,
                                  a.AgeBracketId,
                                  a.ZipBracketId,
                                  a.PlayerIds
                              })
                              .FirstOrDefault();

                if (entity == null)
                    return null;

                return new AgeZipBracket
                {
                    Id = entity.Id,
                    AgeBracketId = entity.AgeBracketId,
                    ZipBracketId = entity.ZipBracketId,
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
