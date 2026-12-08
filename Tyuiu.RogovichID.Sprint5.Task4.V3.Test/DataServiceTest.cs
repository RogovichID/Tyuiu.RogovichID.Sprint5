using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint5.Task4.V3.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task4.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.GetTempFileName();

            File.WriteAllText(path, "3");

            DataService ds = new DataService();

            double res = ds.LoadFromDataFile(path);

            double wait = Math.Round((Math.Sin(3) + 4) / 3 - 1.25 * 3, 3);

            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}