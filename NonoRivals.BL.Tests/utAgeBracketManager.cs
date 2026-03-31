using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utAgeBracketManager : utBase<tblAgeBracket>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();

            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<AgeBracketManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<AgeBracket> results = await new AgeBracketManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            AgeBracket entity = new AgeBracket()
            {
                Name = "Test Age Bracket",
                MinAge = 18,
                MaxAge = 25
            };

            Guid result = await new AgeBracketManager(_options, _logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            AgeBracket entity = (await new AgeBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            entity.Name = "Updated Age Bracket";

            int result = await new AgeBracketManager(_options, _logger).UpdateAsync(entity, true);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            AgeBracket entity = (await new AgeBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            AgeBracket loaded = await new AgeBracketManager(_options, _logger).LoadAgeBracketByIdAsync(entity.Id);

            Assert.AreEqual(entity.Id, loaded.Id);
        }
    }
}