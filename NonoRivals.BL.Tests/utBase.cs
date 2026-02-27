using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;


namespace NonoRivals.BL.Tests
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        
        protected NonoRivalsEntities _context = null!;
        protected IDbContextTransaction? _transaction;
        protected DbContextOptions<NonoRivalsEntities> _options;
        protected IConfigurationRoot _configuration;

        public utBase()
        {
            
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            _configuration = builder.Build();

           
            _options = new DbContextOptionsBuilder<NonoRivalsEntities>()
                .UseSqlServer(_configuration.GetConnectionString("NonoRivalsConnection"))
                .UseLazyLoadingProxies()
                .Options;
        }

        [TestInitialize]
        public virtual void Initialize()
        {
           
            _context = new NonoRivalsEntities(_options);

            
            _transaction = _context.Database.BeginTransaction();
        }

        [TestCleanup]
        public virtual void Cleanup()
        {
            
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
            }

            _context?.Dispose();
        }
    }
}