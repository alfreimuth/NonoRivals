using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        protected NonoRivalsEntities dc;
        protected IDbContextTransaction tx;


        private IConfigurationRoot configuration;
        private DbContextOptions<NonoRivalsEntities> options;

        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<NonoRivalsEntities>()
                .UseSqlServer(configuration.GetConnectionString("NonoRivalsConnection"))
                //.UseLazyLoadingProxies()
                .Options;

            dc = new NonoRivalsEntities(options);
        }

        public List<T> LoadTest()
        {
            return dc.Set<T>().ToList();
        }

        public void LoadTest(int expected)
        {
            Assert.AreEqual(expected, dc.Set<T>().ToList().Count);

        }

        public int InsertTest(T row)
        {
            // Add the row like
            // dc.tblFormats.Add(row);
            dc.Set<T>().Add(row);
            return dc.SaveChanges();
        }

        public int DeleteTest(T row)
        {
            dc.Set<T>().Remove(row);
            return dc.SaveChanges();
        }

        public int UpdateTest(T row)
        {
            // Make the row think that it is modified
            dc.Entry(row).State = EntityState.Modified;
            return dc.SaveChanges();
        }

        [TestInitialize]
        public void Initialize()
        {
            //dc = new NonoRivalsEntities();
            tx = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            tx.Rollback();
            tx.Dispose();
            dc = null;
        }
    }
}
