using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utCell : utBase<tblGrid>
    {
        [TestMethod]
        public void LoadTest()
        {
            var grids = base.LoadTest();
            var cells = grids.SelectMany(g => g.Cells ?? new List<tblCell>()).ToList();
            Assert.AreEqual(100, cells.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            // Find a grid that does not have a cell at (1,1)
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => !g.Cells.Any(c => c.Row == 1 && c.Column == 1));
            Assert.IsNotNull(grid);

            var cell = new tblCell { Row = 1, Column = 1, Value = 1 };
            grid!.Cells.Add(cell);
            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();

            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid);
            var cell = grid!.Cells.First();
            cell.Value = cell.Value == 0 ? 1 : 0;
            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid);
            var cell = grid!.Cells.First();
            grid.Cells.Remove(cell);
            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByRowColumnTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid);
            var cell = grid!.Cells.First();
            var found = grid.Cells.FirstOrDefault(c => c.Row == cell.Row && c.Column == cell.Column);
            Assert.IsNotNull(found);
        }
    }
}
