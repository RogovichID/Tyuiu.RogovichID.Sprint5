
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task1.V24.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            string path = ds.SaveToFileTextData(startValue, stopValue);

            Assert.IsTrue(File.Exists(path));

            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(11, lines.Length);

            Assert.AreEqual("23,92", lines[0]);
            Assert.AreEqual("18,88", lines[1]);
            Assert.AreEqual("13,1", lines[2]);
            Assert.AreEqual("7,24", lines[3]);
            Assert.AreEqual("1,8", lines[4]);
            Assert.AreEqual("-8", lines[5]);
            Assert.AreEqual("-5,7", lines[6]);
            Assert.AreEqual("-11,26", lines[7]);
            Assert.AreEqual("-17,12", lines[8]);
            Assert.AreEqual("-22,88", lines[9]);
            Assert.AreEqual("-27,92", lines[10]);
        }
    }
}
