using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utZipBracket : utBase<tblZipBracket>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(12, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblZipBracket entity = new tblZipBracket();
            entity.Id = Guid.NewGuid();
            entity.Description = "Test Zip Bracket";
            entity.MinZip = 10000;
            entity.MaxZip = 20000;

            int result = InsertTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            item.MinZip = 11000;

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
            tblZipBracket entity = dc.tblZipBrackets.FirstOrDefault(e => e.Id == item!.Id)!;

            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
