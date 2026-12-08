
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
            Assert.AreEqual("-5; 23.92", lines[0]);
            Assert.AreEqual("0; -8.00", lines[5]);
            Assert.AreEqual("5; -27.92", lines[10]);
        }
    }
}
