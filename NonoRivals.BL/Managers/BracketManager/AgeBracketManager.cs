using Microsoft.EntityFrameworkCore.Storage;
using NonoRivals.BL.Models.Brackets;
public static class AgeBracketManager
{
    public static Guid Insert(AgeBracket entity, bool rollback = false)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                IDbContextTransaction transaction = null!;
                if (rollback) transaction = dc.Database.BeginTransaction();

                tblAgeBracket row = new tblAgeBracket();

                
                row.Id = Guid.NewGuid();
                entity.Id = row.Id;

                
                row.Name = entity.Name;
                row.MinAge = entity.MinAge;
                row.MaxAge = entity.MaxAge;


                row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds;

                dc.tblAgeBrackets.Add(row);
                dc.SaveChanges();

                if (rollback) transaction?.Rollback();

                return entity.Id;
            }
        }
        catch
        {
            throw;
        }
    }

    public static int Update(AgeBracket entity, bool rollback = false)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                IDbContextTransaction transaction = null!;
                if (rollback) transaction = dc.Database.BeginTransaction();

                tblAgeBracket row = dc.tblAgeBrackets.FirstOrDefault(a => a.Id == entity.Id)!;

                if (row == null)
                    throw new Exception("Row not found");

                row.Name = entity.Name;
                row.MinAge = entity.MinAge;
                row.MaxAge = entity.MaxAge;
                row.PlayerIds = (ICollection<tblPlayer>)entity.PlayerIds;

                int results = dc.SaveChanges();

                if (rollback) transaction?.Rollback();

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
                IDbContextTransaction transaction = null!;
                if (rollback) transaction = dc.Database.BeginTransaction();

                tblAgeBracket row = dc.tblAgeBrackets.FirstOrDefault(a => a.Id == id)!;

                if (row == null)
                    throw new Exception("Row not found");

                dc.tblAgeBrackets.Remove(row);
                int results = dc.SaveChanges();

                if (rollback) transaction?.Rollback();

                return results;
            }
        }
        catch
        {
            throw;
        }
    }

    public static List<AgeBracket> Load()
    {
        try
        {
            List<AgeBracket> list = new List<AgeBracket>();

            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                (from a in dc.tblAgeBrackets
                 select new
                 {
                     a.Id,
                     a.Name,
                     a.MinAge,
                     a.MaxAge,
                     a.PlayerIds
                 })
                .ToList()
                .ForEach(entity => list.Add(new AgeBracket
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    MinAge = entity.MinAge,
                    MaxAge = entity.MaxAge,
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

    public static AgeBracket LoadById(Guid id)
    {
        try
        {
            using (NonoRivalsEntities dc = new NonoRivalsEntities())
            {
                var entity = (from a in dc.tblAgeBrackets
                              where a.Id == id
                              select new
                              {
                                  a.Id,
                                  a.Name,
                                  a.MinAge,
                                  a.MaxAge,
                                  a.PlayerIds
                              })
                              .FirstOrDefault();

                if (entity == null)
                    return null!;

                return new AgeBracket
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    MinAge = entity.MinAge,
                    MaxAge = entity.MaxAge,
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
