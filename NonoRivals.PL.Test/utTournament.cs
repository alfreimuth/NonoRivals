using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utTournament : utBase<tblTournament>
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
            tblTournament entity = new tblTournament();
            entity.Id = Guid.NewGuid();
            entity.MaxPlayers = 10;
            entity.PoolValue = 70;
            entity.Status = base.LoadTest().FirstOrDefault()!.Status;
            entity.AgeZipBracketId = base.LoadTest().FirstOrDefault()!.AgeZipBracketId;
            entity.StartDate = DateTime.Now;
            entity.EndDate = DateTime.Now.AddDays(14);
            entity.TournamentStatusId = base.LoadTest().FirstOrDefault()!.TournamentStatusId;

            //Need to set the PlayerIds and PrizeSplitId properties as well, but they are not included in the provided code snippet. Assuming they are set correctly, we can proceed with the test.

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();

            item.PoolValue = 100;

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
            tblTournament entity = dc.tblTournaments.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
