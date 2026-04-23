//using Microsoft.Extensions.Logging;
//using NonoRivals.BL.Models.Brackets;
//using NonoRivals.BL.Models.Players;
//using NonoRivals.PL.Entities;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public class utPlayerManager : utBase<tblPlayer>
//    {
//        private ILoggerFactory _loggerFactory = null!;
//        private ILogger _logger = null!;

//        [TestInitialize]
//        public override void Initialize()
//        {
//            base.Initialize();
//            _loggerFactory = LoggerFactory.Create(builder => { });
//            _logger = _loggerFactory.CreateLogger<PlayerManager>();
//        }

//        [TestMethod]
//        public async Task LoadTest()
//        {
//            List<Player> results = await new PlayerManager(_options, _logger).LoadAsync();
//            Assert.IsTrue(results.Count > 0);
//        }

//        [TestMethod]
//        public async Task InsertTest()
//        {
//            AgeBracket ageBracket = (await new AgeBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();
//            ZipBracket zipBracket = (await new ZipBracketManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(ageBracket);
//            Assert.IsNotNull(zipBracket);

//            Player entity = new Player()
//            {
//                Username = "testuser_" + Guid.NewGuid().ToString("N").Substring(0, 8),
//                Email = $"test_{Guid.NewGuid():N}@test.com",
//                Zip = 54911,
//                BirthDate = new DateOnly(2000, 1, 1),
//                password = "Password123!",
//                AgeBracketId = ageBracket.Id,
//                ZipBracketId = zipBracket.Id,
//                CurrentTournamentScore = 0,
//                ThemeId = 1
//            };

//            Guid result = await new PlayerManager(_options, _logger).InsertAsync(entity, true);
//            Assert.AreNotEqual(Guid.Empty, result);
//        }

//        [TestMethod]
//        public async Task UpdateTest()
//        {
//            Player entity = (await new PlayerManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(entity);

//            entity.Username = "updated_" + Guid.NewGuid().ToString("N").Substring(0, 8);

//            int result = await new PlayerManager(_options, _logger).UpdateAsync(entity, true);
//            Assert.IsTrue(result > 0);
//        }

//        [TestMethod]
//        public async Task LoadByIdTest()
//        {
//            Player entity = (await new PlayerManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(entity);

//            Player loaded = await new PlayerManager(_options, _logger).LoadPlayerByIdAsync(entity.Id);

//            Assert.AreEqual(entity.Id, loaded.Id);
//        }
//    }
//}