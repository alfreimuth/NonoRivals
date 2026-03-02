using NuGet.ContentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utPlayer : utBase<tblPlayer>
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
            tblPlayer entity = new tblPlayer();
            entity.Id = new Guid();
            entity.Username = "Delta";
            entity.Email = "Test@gmail.com";
            entity.Zip = 12345;
            entity.Age = 30;
            entity.BirthDate = new DateOnly(1990, 1, 1);
            entity.password = "TestPassword";
            entity.CurrentTournamentScore = 0;
            entity.ThemeId = 1;
            entity.TournamentId = base.LoadTest().FirstOrDefault()!.TournamentId;
            entity.LeaderboardId = base.LoadTest().FirstOrDefault()!.LeaderboardId;
            entity.AgeBracketId = base.LoadTest().FirstOrDefault()!.AgeBracketId;
            entity.ZipBracketId = base.LoadTest().FirstOrDefault()!.ZipBracketId;
            entity.AgeZipBracketId = base.LoadTest().FirstOrDefault()!.AgeZipBracketId;
            int result = InsertTest(entity);
            Assert.AreNotEqual(result, 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();


            item.Email = "UpdateTest@gmail.com";

            int result = UpdateTest(item);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPlayer entity = base.LoadTest().FirstOrDefault(e => e.Username == "Bravo")!;
            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblPlayer entity = dc.tblPlayers.FirstOrDefault(e => e.Id == item!.Id)!;
            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}