using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utClue : utBase<tblClue>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.IsTrue(list.Count > 0, "Clues should exist in database");
        }

        [TestMethod]
        public void InsertTest()
        {
            var grid = dc.tblGrids.FirstOrDefault();
            Assert.IsNotNull(grid, "Grid should exist");

            tblClue entity = new tblClue
            {
                Id = Guid.NewGuid(),
                GridId = grid!.Id,
                ClueType = 0, // 0 = Row
                Index = 99,
                Values = new List<int> { 1, 2, 3 }
            };

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result, "SaveChanges should affect database");

            // Verify the clue was added
            var added = dc.tblClues.FirstOrDefault(c => c.Id == entity.Id);
            Assert.IsNotNull(added, "Clue should be added to database");
            Assert.AreEqual(entity.GridId, added.GridId, "GridId should match");
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            Assert.IsNotNull(item, "Clue should exist");

            var originalValues = new List<int>(item!.Values);
            item.Values = new List<int> { 5, 6 };

            int result = UpdateTest(item);
            Assert.IsTrue(result > 0, "SaveChanges should affect database");

            // Verify the update
            var updated = dc.tblClues.FirstOrDefault(c => c.Id == item.Id);
            Assert.IsNotNull(updated, "Updated clue should exist");
            Assert.AreNotEqual(originalValues.Count, updated.Values.Count, "Values count should be different");
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            Assert.IsNotNull(entity, "Clue should exist to delete");
            var entityId = entity!.Id;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result, "SaveChanges should affect database");

            // Verify deletion
            var deleted = dc.tblClues.FirstOrDefault(e => e.Id == entityId);
            Assert.IsNull(deleted, "Deleted clue should no longer exist");
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            Assert.IsNotNull(item, "Clue should exist");

            var entity = dc.tblClues.FirstOrDefault(e => e.Id == item!.Id);
            Assert.IsNotNull(entity, "Clue should be found by Id");
            Assert.AreEqual(entity.Id, item.Id, "Ids should match");
        }
    }
}
