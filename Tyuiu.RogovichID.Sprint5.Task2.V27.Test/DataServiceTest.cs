using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task2.V27.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task2.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFileTest()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 1, 4, 3 },
                { 1, 1, 4 },
                { 4, 3, 8 }
            };

            string path = ds.SaveToFileTextData(matrix);

            Assert.IsTrue(File.Exists(path));

            Assert.AreEqual(0, matrix[0, 0]);
            Assert.AreEqual(4, matrix[0, 1]);
            Assert.AreEqual(0, matrix[0, 2]);

            Assert.AreEqual(0, matrix[1, 0]);
            Assert.AreEqual(0, matrix[1, 1]);
            Assert.AreEqual(4, matrix[1, 2]);

            Assert.AreEqual(4, matrix[2, 0]);
            Assert.AreEqual(0, matrix[2, 1]);
            Assert.AreEqual(8, matrix[2, 2]);

            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(3, lines.Length);
        }
    }
}