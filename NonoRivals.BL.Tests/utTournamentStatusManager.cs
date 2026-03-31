using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utTournamentStatusManager : utBase<tblTournamentStatus>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();
            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<TournamentStatusManager>();
        }

        [TestMethod]
        public async Task GetStatusIdTest()
        {
            Guid result = await new TournamentStatusManager(_options, _logger)
                .GetStatusIdAsync(TournamentStatus.Open);

            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task ParseStatusTest()
        {
            Guid statusId = await new TournamentStatusManager(_options, _logger)
                .GetStatusIdAsync(TournamentStatus.Open);

            tblTournamentStatus row = await _context.Set<tblTournamentStatus>().FindAsync(statusId);

            Assert.IsNotNull(row);

            TournamentStatus result = new TournamentStatusManager(_options, _logger).ParseStatus(row);

            Assert.AreEqual(TournamentStatus.Open, result);
        }
    }
}