using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utAgeZipBracket : utBase<tblAgeZipBracket>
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
            tblAgeZipBracket entity = new tblAgeZipBracket();
            entity.Id = Guid.NewGuid();
            entity.AgeBracketId = base.LoadTest().FirstOrDefault()!.AgeBracketId;
            entity.ZipBracketId = base.LoadTest().FirstOrDefault()!.ZipBracketId;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.ZipBracketId = base.LoadTest().FirstOrDefault()!.ZipBracketId;

            int result = UpdateTest(item!);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblAgeZipBracket entity = dc.tblAgeZipBrackets.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
