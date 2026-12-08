using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task1.V24.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task1.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFileTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);

            Assert.IsTrue(File.Exists(path));

            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(11, lines.Length);
        }
    }
}