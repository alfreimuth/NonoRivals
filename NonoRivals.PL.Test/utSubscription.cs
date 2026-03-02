using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utSubscription : utBase<tblSubscription>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(1, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            var player = dc.tblPlayers.FirstOrDefault(p => !dc.tblSubscriptions.Any(w => w.PlayerId == p.Id));
            var status = dc.tblSubscriptionStatuses.FirstOrDefault()!;

            tblSubscription entity = new tblSubscription();
            entity.Id = Guid.NewGuid();
            entity.PlayerId = player.Id;
            entity.SubscriptionStatusId = status.Id;
            entity.StartDate = DateTime.Now;
            entity.AutoRenew = true;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.SubscriptionStatusId = dc.tblSubscriptionStatuses.OrderBy(i => i.Id).Last().Id;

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
            tblSubscription entity = dc.tblSubscriptions.FirstOrDefault(e => e.Id == item!.Id);
            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
