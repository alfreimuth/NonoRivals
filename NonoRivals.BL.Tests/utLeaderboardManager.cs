//using Microsoft.Extensions.Logging;
//using NonoRivals.BL.Models.Players;
//using NonoRivals.BL.Models.Tournaments;
//using NonoRivals.PL.Entities;
//using NonoRivals.BL.Managers;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public class utLeaderboardManager : utBase<tblLeaderboard>
//    {
//        private ILoggerFactory _loggerFactory;
//        private ILogger _logger;

//        [TestInitialize]
//        public override void Initialize()
//        {
//            base.Initialize();
//            _loggerFactory = LoggerFactory.Create(builder => { });
//            _logger = _loggerFactory.CreateLogger<LeaderboardManager>();
//        }

//        [TestMethod]
//        public async Task LoadTest()
//        {
//            List<Leaderboard> results = await new LeaderboardManager(_options, _logger).LoadAsync();
//            Assert.IsNotNull(results);
//        }

//        [TestMethod]
//        public async Task InsertTest()
//        {
//            Leaderboard entity = await CreateTestLeaderboardAsync();

//            Guid result = await new LeaderboardManager(_options, _logger).InsertAsync(entity, true);

//            Assert.AreNotEqual(Guid.Empty, result);
//        }

//        [TestMethod]
//        public async Task UpdateTest()
//        {
//            Leaderboard entity = (await new LeaderboardManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            if (entity == null)
//            {
//                entity = await CreateTestLeaderboardAsync();
//                Guid id = await new LeaderboardManager(_options, _logger).InsertAsync(entity, false);
//                entity = await new LeaderboardManager(_options, _logger).LoadLeaderboardByIdAsync(id);
//            }

//            entity.Score += 5;

//            int result = await new LeaderboardManager(_options, _logger).UpdateAsync(entity, true);
//            Assert.IsTrue(result > 0);
//        }

//        [TestMethod]
//        public async Task LoadByIdTest()
//        {
//            Leaderboard entity = (await new LeaderboardManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            if (entity == null)
//            {
//                entity = await CreateTestLeaderboardAsync();
//                Guid id = await new LeaderboardManager(_options, _logger).InsertAsync(entity, false);
//                entity = await new LeaderboardManager(_options, _logger).LoadLeaderboardByIdAsync(id);
//            }

//            Assert.IsNotNull(entity);

//            Leaderboard loaded = await new LeaderboardManager(_options, _logger)
//                .LoadLeaderboardByIdAsync(entity.Id);

//            Assert.AreEqual(entity.Id, loaded.Id);
//        }

//        [TestMethod]
//        public async Task LoadByTournamentIdAndPlayerIdTest()
//        {
//            Leaderboard entity = (await new LeaderboardManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            if (entity == null)
//            {
//                entity = await CreateTestLeaderboardAsync();
//                Guid id = await new LeaderboardManager(_options, _logger).InsertAsync(entity, false);
//                entity = await new LeaderboardManager(_options, _logger).LoadLeaderboardByIdAsync(id);
//            }

//            Assert.IsNotNull(entity);

//            Leaderboard loaded = await new LeaderboardManager(_options, _logger)
//                .LoadByTournamentIdAndPlayerIdAsync(entity.TournamentId, entity.PlayerId);

//            Assert.AreEqual(entity.Id, loaded.Id);
//        }

//        [TestMethod]
//        public async Task GetRankTest()
//        {
//            Leaderboard entity = (await new LeaderboardManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            if (entity == null)
//            {
//                entity = await CreateTestLeaderboardAsync();
//                Guid id = await new LeaderboardManager(_options, _logger).InsertAsync(entity, false);
//                entity = await new LeaderboardManager(_options, _logger).LoadLeaderboardByIdAsync(id);
//            }

//            Assert.IsNotNull(entity);

//            int rank = await new LeaderboardManager(_options, _logger)
//                .GetRankAsync(entity.TournamentId, entity.PlayerId);

//            Assert.IsTrue(rank > 0);
//        }

//        private async Task<Leaderboard> CreateTestLeaderboardAsync()
//        {
//            List<Player> players = await new PlayerManager(_options, _logger).LoadAsync();
//            List<Tournament> tournaments = await new TournamentManager(_options, _logger).LoadAsync();
//            List<Leaderboard> existing = await new LeaderboardManager(_options, _logger).LoadAsync();

//            Assert.IsTrue(players.Count > 0, "No players found for leaderboard test.");
//            Assert.IsTrue(tournaments.Count > 0, "No tournaments found for leaderboard test.");

//            foreach (Player player in players)
//            {
//                foreach (Tournament tournament in tournaments)
//                {
//                    bool exists = existing.Any(x =>
//                        x.PlayerId == player.Id &&
//                        x.TournamentId == tournament.Id);

//                    if (!exists)
//                    {
//                        return new Leaderboard
//                        {
//                            PlayerId = player.Id,
//                            TournamentId = tournament.Id,
//                            Score = 10
//                        };
//                    }
//                }
//            }

//            Assert.Inconclusive("No unused Player/Tournament combination exists for leaderboard testing.");
//            return null!;
//        }
//    }
//}