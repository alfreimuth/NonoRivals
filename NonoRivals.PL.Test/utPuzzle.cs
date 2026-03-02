using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utPuzzle : utBase<tblPuzzle>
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
            var grid = dc.tblGrids.FirstOrDefault(g => !dc.tblPuzzles.Any(p => p.GridId == g.Id))!;

            tblPuzzle entity = new tblPuzzle();
            entity.Id = Guid.NewGuid();
            entity.GridId = grid.Id;
            entity.PuzzleStorageId = base.LoadTest().FirstOrDefault()!.PuzzleStorageId;
            entity.IsChecked = false;
            entity.PuzzleErrors = 0;
            entity.PuzzleScore = 10;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.PuzzleScore = 25;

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
            tblPuzzle entity = dc.tblPuzzles.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
