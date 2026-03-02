using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utPrizeSplit : utBase<tblPrizeSplit>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(3, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblPrizeSplit entity = new tblPrizeSplit();
            entity.Id = Guid.NewGuid();
            entity.Place = 1;
            entity.Percent = 50;
            entity.TournamentId = base.LoadTest().FirstOrDefault()!.TournamentId;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault()!;
            item.Percent = 60;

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
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblPrizeSplit entity = dc.tblPrizeSplits.FirstOrDefault(e => e.Id == item!.Id)!;
            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
