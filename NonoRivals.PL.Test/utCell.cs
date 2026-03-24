using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utCell : utBase<tblGrid>
    {
        [TestMethod]
        public void LoadTest()
        {
            var grids = dc.tblGrids.Include(g => g.Cells).ToList();
            var cells = grids.SelectMany(g => g.Cells ?? new List<tblCell>()).ToList();
            Assert.IsTrue(cells.Count > 0, "Expected cells to be loaded");
        }

        [TestMethod]
        public void InsertTest()
        {
            // Find a grid and add a cell at a location that doesn't exist
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault();
            Assert.IsNotNull(grid, "Grid should exist");

            // Find an empty cell location (if grid is full, create at a new spot)
            var occupiedCells = grid!.Cells.ToHashSet();
            var newRow = 5;
            var newCol = 5;

            // Make sure this cell doesn't already exist
            while (occupiedCells.Any(c => c.Row == newRow && c.Column == newCol))
            {
                newCol++;
                if (newCol >= 10)
                {
                    newCol = 0;
                    newRow++;
                }
            }

            var newCell = new tblCell { Row = newRow, Column = newCol, Value = 1 };
            grid.Cells.Add(newCell);
            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();

            Assert.AreNotEqual(0, result, "SaveChanges should affect database");
            Assert.IsTrue(grid.Cells.Any(c => c.Row == newRow && c.Column == newCol), "Cell should be added to grid");
        }

        [TestMethod]
        public void UpdateTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid, "Grid with cells should exist");

            var originalValue = grid!.Cells.First().Value;
            var cell = grid.Cells.First();
            var newValue = cell.Value == 0 ? 1 : 0;
            cell.Value = newValue;

            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();

            Assert.IsTrue(result > 0, "SaveChanges should affect database");
            Assert.AreNotEqual(originalValue, cell.Value, "Cell value should be updated");
        }

        [TestMethod]
        public void DeleteTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid, "Grid with cells should exist");

            var cellCount = grid!.Cells.Count;
            var cellToDelete = grid.Cells.First();
            var deletedRow = cellToDelete.Row;
            var deletedCol = cellToDelete.Column;

            grid.Cells.Remove(cellToDelete);
            dc.Entry(grid).State = EntityState.Modified;
            int result = dc.SaveChanges();

            Assert.AreNotEqual(0, result, "SaveChanges should affect database");
            Assert.AreEqual(cellCount - 1, grid.Cells.Count, "Cell count should decrease");
            Assert.IsFalse(grid.Cells.Any(c => c.Row == deletedRow && c.Column == deletedCol), "Deleted cell should not exist");
        }

        [TestMethod]
        public void LoadByRowColumnTest()
        {
            var grid = dc.tblGrids.Include(g => g.Cells).FirstOrDefault(g => g.Cells.Any());
            Assert.IsNotNull(grid, "Grid with cells should exist");

            var cell = grid!.Cells.First();
            var found = grid.Cells.FirstOrDefault(c => c.Row == cell.Row && c.Column == cell.Column);

            Assert.IsNotNull(found, "Cell should be found by row and column");
            Assert.AreEqual(cell.Row, found.Row, "Row should match");
            Assert.AreEqual(cell.Column, found.Column, "Column should match");
        }
    }
}
