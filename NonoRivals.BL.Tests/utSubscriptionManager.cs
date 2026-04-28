using Microsoft.Extensions.Logging;
using NonoRivals.BL.Managers;
using NonoRivals.BL.Models.Players;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Tests
{
    [TestClass]
    public class utSubscriptionManager : utBase<tblSubscription>
    {
        private ILoggerFactory _loggerFactory = null!;
        private ILogger _logger = null!;

        [TestInitialize]
        public override void Initialize()
        {
            base.Initialize();
            _loggerFactory = LoggerFactory.Create(builder => { });
            _logger = _loggerFactory.CreateLogger<SubscriptionManager>();
        }

        [TestMethod]
        public async Task LoadTest()
        {
            List<Subscription> results = await new SubscriptionManager(_options, _logger).LoadAsync();
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Player player = (await new PlayerManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(player);

            Subscription entity = new Subscription()
            {
                PlayerId = player.Id,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.Now,
                EndDate = null,
                AutoRenew = true,
                HoldUntil = null,
                CreatedOn = DateTime.Now
            };

            Guid result = await new SubscriptionManager(_options, _logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Subscription entity = (await new SubscriptionManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            entity.Status = SubscriptionStatus.Suspended;
            entity.AutoRenew = !entity.AutoRenew;

            int result = await new SubscriptionManager(_options, _logger).UpdateAsync(entity, true);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Subscription entity = (await new SubscriptionManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            Subscription loaded = await new SubscriptionManager(_options, _logger)
                .LoadSubscriptionByIdAsync(entity.Id);

            Assert.AreEqual(entity.Id, loaded.Id);
        }

        [TestMethod]
        public async Task LoadByPlayerIdTest()
        {
            Subscription entity = (await new SubscriptionManager(_options, _logger).LoadAsync()).FirstOrDefault();

            Assert.IsNotNull(entity);

            List<Subscription> loaded = await new SubscriptionManager(_options, _logger)
                .LoadAsync(entity.PlayerId);

            Assert.IsTrue(loaded.Count > 0);
            Assert.IsTrue(loaded.All(x => x.PlayerId == entity.PlayerId));
        }
    }
}