using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utCell : utBase<tblCell>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(100, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblCell entity = new tblCell();
            entity.Id = Guid.NewGuid();
            entity.GridId = dc.tblGrids.FirstOrDefault(g => !dc.tblCells.Any(c => c.GridId == g.Id && c.Row == 1 && c.Column == 1)).Id;
            entity.Column = 1;
            entity.Row = 1;
            entity.value = tblCell.Value.filled;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.GridId = dc.tblGrids.OrderBy(i => i.Id).Last()!.Id;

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
            tblCell entity = dc.tblCells.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
