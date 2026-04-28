using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.PL.Entities;
using NonoRivals.BL.Managers;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utTournamentManager : utBase<tblTournament>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger<TournamentManager> _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();
            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<TournamentManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<Tournament> results = await new TournamentManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            AgeZipBracket ageZipBracket = (await new AgeZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(ageZipBracket);

            Tournament entity = new Tournament()
            {
                AgeZipBracketId = ageZipBracket.Id,
                MaxPlayers = 16,
                PoolValue = 100m,
                TAZBNumber = 1,
                Status = TournamentStatus.Open,
                CreatedOn = DateTime.Now,
                StartDate = DateTime.Now.AddDays(1),
                EndDate = DateTime.Now.AddDays(7),
                Prizes = new List<PrizeSplit>()
        {
            new PrizeSplit { Place = 1, Percent = 70m },
            new PrizeSplit { Place = 2, Percent = 20m },
            new PrizeSplit { Place = 3, Percent = 10m }
        }
            };

            Guid result = await new TournamentManager(_options, _logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Tournament entity = (await new TournamentManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            entity.MaxPlayers += 2;
            entity.PoolValue += 25m;
            entity.Status = TournamentStatus.Active;

            int result = await new TournamentManager(_options, _logger).UpdateAsync(entity, true);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Tournament entity = (await new TournamentManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            Tournament loaded = await new TournamentManager(_options, _logger)
                .LoadTournamentByIdAsync(entity.Id);

            Assert.AreEqual(entity.Id, loaded.Id);
        }

        [TestMethod]
        public async Task LoadByAgeZipBracketIdTest()
        {
            Tournament entity = (await new TournamentManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            List<Tournament> loaded = await new TournamentManager(_options, _logger)
                .LoadAsync(entity.AgeZipBracketId);

            Assert.IsTrue(loaded.Count > 0);
            Assert.IsTrue(loaded.All(x => x.AgeZipBracketId == entity.AgeZipBracketId));
        }
    }
}