using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Players;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utSubscriptionStatusManager : utBase<tblSubscriptionStatus>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();
            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<SubscriptionStatusManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<SubscriptionStatus> results = await new SubscriptionStatusManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task GetStatusIdTest()
        {
            Guid result = await new SubscriptionStatusManager(_options, _logger)
                .GetStatusIdAsync(SubscriptionStatus.Active);

            Assert.AreNotEqual(Guid.Empty, result);
        }
    }
}