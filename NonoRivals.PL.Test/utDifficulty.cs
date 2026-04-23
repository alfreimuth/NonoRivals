using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utDifficulty : utBase<tblDifficulty>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(4, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblDifficulty entity = new tblDifficulty();
            entity.Id = Guid.NewGuid();
            entity.Name = "Test Difficulty";

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.Name = "Updated Difficulty";

            int result = UpdateTest(item!);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault(p => !dc.tblGrids.Any(w => w.DifficultyId == p.Ids));
            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
            //Cannot be deleted due to foreign key constraints with tblGrid.
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblDifficulty entity = dc.tblDifficulties.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
