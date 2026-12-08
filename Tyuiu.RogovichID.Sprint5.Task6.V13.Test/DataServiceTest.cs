using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint5.Task6.V13.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint5.Task6.V13.Test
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
                File.WriteAllText(path, "abccdeccf");

                int result = ds.LoadFromDataFile(path);

                Assert.AreEqual(2, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}