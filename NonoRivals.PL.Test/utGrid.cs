using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utGrid : utBase<tblGrid>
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
            tblGrid entity = new tblGrid();
            entity.Id = Guid.NewGuid();
            entity.DifficultyId = base.LoadTest().FirstOrDefault()!.DifficultyId;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.DifficultyId = dc.tblDifficulties.OrderBy(i => i.Id).Last()!.Ids;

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
            tblGrid entity = dc.tblGrids.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
