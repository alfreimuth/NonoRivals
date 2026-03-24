using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utClue : utBase<tblClue>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(20, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblClue entity = new tblClue();
            entity.Id = Guid.NewGuid();
            // 0 = Row, 1 = Column
            entity.ClueType = 0;
            entity.Values = new List<int> { 1 };
            entity.GridId = dc.tblGrids.OrderBy(i => i.Id).Last()!.Id;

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
            tblClue entity = dc.tblClues.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
