using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utAgeZipBracket : utBase<tblAgeZipBracket>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();

            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<AgeZipBracketManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<AgeZipBracket> results = await new AgeZipBracketManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            AgeBracket age = (await new AgeBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();
            ZipBracket zip = (await new ZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(age);
            Assert.IsNotNull(zip);

            AgeZipBracket entity = new AgeZipBracket()
            {
                AgeBracketId = age.Id,
                ZipBracketId = zip.Id
            };

            Guid result = await new AgeZipBracketManager(_options, _logger).InsertAsync(entity, true);

            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            AgeZipBracket entity = (await new AgeZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            AgeBracket newAge = (await new AgeBracketManager(_options, _logger).LoadAsync())
                .FirstOrDefault(x => x.Id != entity.AgeBracketId);

            if (newAge != null)
            {
                entity.AgeBracketId = newAge.Id;
            }

            int result = await new AgeZipBracketManager(_options, _logger).UpdateAsync(entity, true);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            AgeZipBracket entity = (await new AgeZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            AgeZipBracket loaded = await new AgeZipBracketManager(_options, _logger)
                .LoadAgeZipBracketByIdAsync(entity.Id);

            Assert.AreEqual(entity.Id, loaded.Id);
        }
    }
}