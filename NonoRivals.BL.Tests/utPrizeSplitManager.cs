//using Microsoft.Extensions.Logging;
//using NonoRivals.BL.Models.Tournaments;
//using NonoRivals.PL.Entities;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public class utPrizeSplitManager : utBase<tblPrizeSplit>
//    {
//        private ILoggerFactory _loggerFactory = null!;
//        private ILogger _logger = null!;

//        [TestInitialize]
//        public override void Initialize()
//        {
//            base.Initialize();
//            _loggerFactory = LoggerFactory.Create(builder => { });
//            _logger = _loggerFactory.CreateLogger<PrizeSplitManager>();
//        }

//        [TestMethod]
//        public async Task LoadByTournamentIdTest()
//        {
//            Tournament tournament = (await new TournamentManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(tournament);

//            List<PrizeSplit> results = await new PrizeSplitManager(_options, _logger)
//                .LoadByTournamentIdAsync(tournament.Id);

//            Assert.IsNotNull(results);
//        }

//        [TestMethod]
//        public async Task ReplaceTournamentSplitsTest()
//        {
//            Tournament tournament = (await new TournamentManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(tournament);

//            List<PrizeSplit> splits = new List<PrizeSplit>()
//            {
//                new PrizeSplit
//                {
//                    Place = 1,
//                    Percent = 60m,
//                    TournamentId = tournament.Id
//                },
//                new PrizeSplit
//                {
//                    Place = 2,
//                    Percent = 30m,
//                    TournamentId = tournament.Id
//                },
//                new PrizeSplit
//                {
//                    Place = 3,
//                    Percent = 10m,
//                    TournamentId = tournament.Id
//                }
//            };

//            int result = await new PrizeSplitManager(_options, _logger)
//                .ReplaceTournamentSplitsAsync(tournament.Id, splits, true);

//            Assert.IsTrue(result > 0);
//        }
//    }
//}