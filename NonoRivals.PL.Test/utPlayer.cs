using NuGet.ContentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL
{
    [TestClass]
    public class utPlayer : utBase<tblPlayer>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(0, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblPlayer entity = new tblPlayer();
            entity.Id = new Guid();
            entity.Username = "TestUser";
            entity.Email = "Test@gmail.com";
            entity.Zip = 12345;
            entity.Age = 30;
            entity.BirthDate = new DateOnly(1990, 1, 1);
            entity.password = "TestPassword";
            entity.CurrentTournamentScore = 0;
            entity.ThemeId = 1;
            entity.TournamentId = new Guid();
            entity.LeaderboardId = new Guid();
            entity.AgeBracketId = new Guid();
            entity.ZipBracketId = new Guid();
            entity.AgeZipBracketId = new Guid();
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
            tblPlayer entity = base.LoadTest().FirstOrDefault(e => e.Username == "Other")!;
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