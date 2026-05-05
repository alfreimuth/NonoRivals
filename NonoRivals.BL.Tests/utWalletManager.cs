//using Microsoft.Extensions.Logging;
//using NonoRivals.BL.Managers;
//using NonoRivals.BL.Models.Players;
//using NonoRivals.PL.Entities;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public class utWalletManager : utBase<tblWallet>
//    {
//        private ILoggerFactory _loggerFactory = null!;
//        private ILogger _logger = null!;

//        [TestInitialize]
//        public override void Initialize()
//        {
//            base.Initialize();
//            _loggerFactory = LoggerFactory.Create(builder => { });
//            _logger = _loggerFactory.CreateLogger<WalletManager>();
//        }

//        [TestMethod]
//        public async Task LoadTest()
//        {
//            List<Wallet> results = await new WalletManager(_options, _logger).LoadAsync();
//            Assert.IsTrue(results.Count > 0);
//        }

//        [TestMethod]
//        public async Task InsertTest()
//        {
//            Player player = (await new PlayerManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(player);

//            Wallet entity = new Wallet()
//            {
//                PlayerId = player.Id,
//                Balance = 25.50,
//                PendingEarnings = 10.00,
//                LifetimeEarnings = 100.00,
//                LastUpdated = DateTime.Now
//            };

//            Guid result = await new WalletManager(_options, _logger).InsertAsync(entity, true);
//            Assert.AreNotEqual(Guid.Empty, result);
//        }

//        [TestMethod]
//        public async Task UpdateTest()
//        {
//            Wallet entity = (await new WalletManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(entity);

//            entity.Balance += 5.00;
//            entity.LastUpdated = DateTime.Now;

//            int result = await new WalletManager(_options, _logger).UpdateAsync(entity, true);
//            Assert.IsTrue(result > 0);
//        }

//        [TestMethod]
//        public async Task LoadByIdTest()
//        {
//            Wallet entity = (await new WalletManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(entity);

//            Wallet loaded = await new WalletManager(_options, _logger)
//                .LoadWalletByIdAsync(entity.Id);

//            Assert.AreEqual(entity.Id, loaded.Id);
//        }

//        [TestMethod]
//        public async Task LoadByPlayerIdTest()
//        {
//            Wallet entity = (await new WalletManager(_options, _logger).LoadAsync()).FirstOrDefault();

//            Assert.IsNotNull(entity);

//            Wallet loaded = await new WalletManager(_options, _logger)
//                .LoadWalletByPlayerIdAsync(entity.PlayerId);

//            Assert.AreEqual(entity.PlayerId, loaded.PlayerId);
//        }
//    }
//}