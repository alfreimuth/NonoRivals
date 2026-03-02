using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utWallet : utBase<tblWallet>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(2, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            var playerWithoutWallet = dc.tblPlayers.FirstOrDefault(p => !dc.tblWallets.Any(w => w.PlayerId == p.Id));

            tblWallet entity = new tblWallet();
            entity.Id = Guid.NewGuid();
            entity.PlayerId = playerWithoutWallet!.Id;
            entity.Balance = 0;
            entity.PendingEarnings = 0;
            entity.LifetimeEarnings = 200;
            entity.LastUpdated = DateTime.Now;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault()!;
            item.Balance += 10;

            int result = UpdateTest(item);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            var item = base.LoadTest().FirstOrDefault()!;
            int result = DeleteTest(item);
            Assert.AreNotEqual(0, result);
        }
        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblWallet entity = dc.tblWallets.FirstOrDefault(e => e.Id == item!.Id)!;
            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
