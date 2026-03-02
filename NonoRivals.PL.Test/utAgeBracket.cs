using System;
using System.Collections.Generic;
using System.Text;

namespace NonoRivals.PL.Test
{
    [TestClass]
    public class utAgeBracket : utBase<tblAgeBracket>
    {
        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(25, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            tblAgeBracket entity = new tblAgeBracket();
            entity.Id = new Guid();
            entity.Name = "InsertTest";
            entity.MinAge = 1;
            entity.MaxAge = 2;
            int result = InsertTest(entity);
            Assert.AreNotEqual(result, 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();


            item.Name = "UpdateTest";

            int result = UpdateTest(item);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblAgeBracket entity = base.LoadTest().FirstOrDefault(e => e.Name == "0-4")!;
            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            tblAgeBracket entity = dc.tblAgeBrackets.FirstOrDefault(e => e.Id == item!.Id)!;
            Assert.AreEqual(entity.Id, item!.Id);
        }
    }
}
