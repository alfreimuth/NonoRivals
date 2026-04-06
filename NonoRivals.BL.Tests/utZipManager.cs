using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utZipBracketManager : utBase<tblZipBracket>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();

            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<ZipBracketManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<ZipBracket> results = await new ZipBracketManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            ZipBracket entity = new ZipBracket()
            {
                Description = "Test Zip Bracket",
                MinZip = 54911,
                MaxZip = 54915
            };

            Guid result = await new ZipBracketManager(_options, _logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            ZipBracket entity = (await new ZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            entity.Description = "Updated Zip Bracket";

            int result = await new ZipBracketManager(_options, _logger).UpdateAsync(entity, true);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            ZipBracket entity = (await new ZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            ZipBracket loaded = await new ZipBracketManager(_options, _logger)
                .LoadZipBracketByIdAsync(entity.Id);

            Assert.AreEqual(entity.Id, loaded.Id);
        }
    }
}