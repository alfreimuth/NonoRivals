using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utPuzzle : utBase<tblPuzzle>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.IsTrue(list.Count > 0, "Puzzles should exist in database");
        }

        [TestMethod]
        public void InsertTest()
        {
            // Find a grid that doesn't already have a puzzle
            var grid = dc.tblGrids.FirstOrDefault(g => !dc.tblPuzzles.Any(p => p.GridId == g.Id));
            Assert.IsNotNull(grid, "Grid without puzzle should exist");

            // Get an existing puzzle storage
            var puzzleStorage = dc.tblPuzzleStorages.FirstOrDefault();
            Assert.IsNotNull(puzzleStorage, "PuzzleStorage should exist");

            tblPuzzle entity = new tblPuzzle
            {
                Id = Guid.NewGuid(),
                GridId = grid!.Id,
                PuzzleStorageId = puzzleStorage!.Id,
                IsChecked = false,
                PuzzleErrors = 0,
                PuzzleScore = 10
            };

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result, "SaveChanges should affect database");

            // Verify insertion
            var inserted = dc.tblPuzzles.FirstOrDefault(p => p.Id == entity.Id);
            Assert.IsNotNull(inserted, "Inserted puzzle should exist in database");
            Assert.AreEqual(10, inserted.PuzzleScore, "PuzzleScore should match");
        }

        [TestMethod]
        public void UpdateTest()
        {
            // Load puzzle with related data
            var item = dc.tblPuzzles.Include(p => p.Grid).Include(p => p.PuzzleStorage).FirstOrDefault();
            Assert.IsNotNull(item, "Puzzle should exist to update");

            var originalScore = item!.PuzzleScore;
            var newScore = 25;
            item.PuzzleScore = newScore;

            // Mark the entire entity as modified to ensure all properties are tracked
            dc.Entry(item).State = EntityState.Modified;
            int result = dc.SaveChanges();

            Assert.IsTrue(result > 0, "SaveChanges should affect database");

            // Verify update by reloading from database
            var updated = dc.tblPuzzles.FirstOrDefault(p => p.Id == item.Id);
            Assert.IsNotNull(updated, "Updated puzzle should exist");
            Assert.AreEqual(newScore, updated.PuzzleScore, $"PuzzleScore should be {newScore}, but was {updated.PuzzleScore}");
            Assert.AreNotEqual(originalScore, updated.PuzzleScore, "Score should have changed");
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            Assert.IsNotNull(entity, "Puzzle should exist to delete");
            var entityId = entity!.Id;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result, "SaveChanges should affect database");

            // Verify deletion
            var deleted = dc.tblPuzzles.FirstOrDefault(p => p.Id == entityId);
            Assert.IsNull(deleted, "Deleted puzzle should no longer exist in database");
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            Assert.IsNotNull(item, "Puzzle should exist");

            var entity = dc.tblPuzzles.FirstOrDefault(e => e.Id == item!.Id);
            Assert.IsNotNull(entity, "Puzzle should be found by Id");
            Assert.AreEqual(entity.Id, item.Id, "Ids should match");
        }
    }
}
