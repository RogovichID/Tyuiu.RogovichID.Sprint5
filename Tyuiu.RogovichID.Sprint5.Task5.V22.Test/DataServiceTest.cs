using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint5.Task5.V22.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task5.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "12 8 15 20 4 16 7");

                double result = ds.LoadFromDataFile(path);

                Assert.AreEqual(4.0, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}