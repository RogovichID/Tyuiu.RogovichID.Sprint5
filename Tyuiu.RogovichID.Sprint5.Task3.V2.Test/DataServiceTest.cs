using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.RogovichID.Sprint5.Task3.V2.Lib;

namespace Tyuiu.RogovichID.Sprint5.Task3.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFileTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.IsTrue(File.Exists(path));

            double result;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(path)))
            {
                result = reader.ReadDouble();
            }

            Assert.AreEqual(6.695, result, 0.001);
        }
    }
}