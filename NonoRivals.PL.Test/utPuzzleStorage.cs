using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utPuzzleStorage : utBase<tblPuzzleStorage>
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
            tblPuzzleStorage entity = new tblPuzzleStorage();
            entity.Id = Guid.NewGuid();
            entity.PlayerId = dc.tblPlayers.FirstOrDefault(p => !dc.tblPuzzleStorages.Any(s => s.PlayerId == p.Id))!.Id;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.PlayerId = dc.tblPlayers.FirstOrDefault(p => !dc.tblPuzzleStorages.Any(s => s.PlayerId == p.Id))!.Id;

            int result = UpdateTest(item!);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            int result = DeleteTest(entity!);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblPuzzleStorage entity = dc.tblPuzzleStorages.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
